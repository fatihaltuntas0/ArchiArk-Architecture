using ArchiArk.Business.DTOs.Common;
using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.NewsDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.NewsServices
{
    public class NewsService(
            IGenericRepository<News> newsRepository,
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<Tag> tagRepository,
            IGenericRepository<Comment> commentRepository,
            IUnitOfWork unitOfWork,
            IValidator<News> validator
        ) : INewsService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateNewsDto createNewsDto)
        {
            var news = createNewsDto.Adapt<News>();
            var validationResult = await validator.ValidateAsync(news);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await categoryRepository.GetByIdAsync(news.CategoryId) is null)
            {
                return BaseResult<object>.Fail("Category not found.", ErrorType.NotFound);
            }

            var tags = await FindTagsAsync(createNewsDto.TagIds);
            if (tags is null)
            {
                return BaseResult<object>.Fail("Geçersiz etiket.");
            }

            news.Tags = tags;
            await newsRepository.CreateAsync(news);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var news = await newsRepository.GetByIdAsync(id);
            if (news is null)
            {
                return BaseResult<object>.Fail("News not found.", ErrorType.NotFound);
            }

            // Cascade the soft delete by hand (see TeamMemberService): children first, then the parent.
            var comments = await commentRepository.GetQueryable().Where(x => x.NewsId == id).ToListAsync();
            foreach (var comment in comments)
            {
                commentRepository.Delete(comment);
            }

            newsRepository.Delete(news);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultNewsDto>>> GetAllAsync()
        {
            var entities = await newsRepository.GetQueryable()
                .Include(x => x.Category)
                .Include(x => x.Tags)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultNewsDto>>.Success(entities.Adapt<List<ResultNewsDto>>());
        }

        public async Task<BaseResult<List<ResultNewsDto>>> GetPublishedAsync(NewsFilterDto filter)
        {
            var take = Math.Clamp(filter.Take ?? 10, 1, 50);

            var entities = await BuildPublishedQuery(filter)
                .Take(take)
                .Include(x => x.Category)
                .Include(x => x.Tags)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultNewsDto>>.Success(entities.Adapt<List<ResultNewsDto>>());
        }

        public async Task<BaseResult<PagedResultDto<ResultNewsDto>>> GetPublishedPagedAsync(NewsFilterDto filter)
        {
            var page = Math.Max(filter.Page ?? 1, 1);
            var pageSize = Math.Clamp(filter.PageSize ?? 6, 1, 50);

            var query = BuildPublishedQuery(filter);
            var totalCount = await query.CountAsync();

            var entities = await query
                .Skip((int)Math.Min((long)(page - 1) * pageSize, int.MaxValue))
                .Take(pageSize)
                .Include(x => x.Category)
                .Include(x => x.Tags)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<PagedResultDto<ResultNewsDto>>.Success(new PagedResultDto<ResultNewsDto>
            {
                Items = entities.Adapt<List<ResultNewsDto>>(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        // Shared filter + ordering of the published lists (plain and paged)
        private IQueryable<News> BuildPublishedQuery(NewsFilterDto filter)
        {
            // Only news whose publish date has come (DateTime.Now, same clock as the audit interceptor).
            var query = newsRepository.GetQueryable().Where(x => x.PublishDate <= DateTime.Now);

            if (filter.CategoryId is { } categoryId)
            {
                query = query.Where(x => x.CategoryId == categoryId);
            }

            if (filter.TagId is { } tagId)
            {
                query = query.Where(x => x.Tags.Any(t => t.Id == tagId));
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var term = filter.Search.Trim();
                query = query.Where(x => x.Title.Contains(term) || x.ShortDescription.Contains(term));
            }

            return query.OrderByDescending(x => x.PublishDate).ThenBy(x => x.Id);
        }

        public async Task<BaseResult<ResultNewsDto>> GetByIdAsync(Guid id)
        {
            var news = await newsRepository.GetQueryable()
                .Include(x => x.Category)
                .Include(x => x.Tags)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (news is null)
            {
                return BaseResult<ResultNewsDto>.Fail("News not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultNewsDto>.Success(news.Adapt<ResultNewsDto>());
        }

        public async Task<BaseResult<ResultNewsDto>> GetPublishedByIdAsync(Guid id)
        {
            // Same "published" rule as GetPublishedAsync; drafts and scheduled news look like missing records.
            var news = await newsRepository.GetQueryable()
                .Include(x => x.Category)
                .Include(x => x.Tags)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.PublishDate <= DateTime.Now);

            if (news is null)
            {
                return BaseResult<ResultNewsDto>.Fail("News not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultNewsDto>.Success(news.Adapt<ResultNewsDto>());
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateNewsDto updateNewsDto)
        {
            // Load with the Tags collection: the tracked instance is what we edit below.
            var news = await newsRepository.GetQueryable()
                .Include(x => x.Tags)
                .FirstOrDefaultAsync(x => x.Id == updateNewsDto.Id);

            if (news is null)
            {
                return BaseResult<object>.Fail("News not found.", ErrorType.NotFound);
            }

            updateNewsDto.Adapt(news);

            var validationResult = await validator.ValidateAsync(news);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await categoryRepository.GetByIdAsync(news.CategoryId) is null)
            {
                return BaseResult<object>.Fail("Category not found.", ErrorType.NotFound);
            }

            var tags = await FindTagsAsync(updateNewsDto.TagIds);
            if (tags is null)
            {
                return BaseResult<object>.Fail("Geçersiz etiket.");
            }

            // Replace the whole collection with the requested items (an empty list clears it).
            news.Tags.Clear();
            foreach (var tag in tags)
            {
                news.Tags.Add(tag);
            }

            newsRepository.Update(news);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }

        // Returns null when any id is unknown (or soft-deleted); duplicates in the request are ignored.
        private async Task<List<Tag>?> FindTagsAsync(List<Guid>? ids)
        {
            var distinctIds = (ids ?? []).Distinct().ToList();
            var found = await tagRepository.GetQueryable().Where(x => distinctIds.Contains(x.Id)).ToListAsync();

            return found.Count == distinctIds.Count ? found : null;
        }
    }
}
