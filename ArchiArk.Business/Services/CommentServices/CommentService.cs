using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.CommentDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.CommentServices
{
    public class CommentService(
            IGenericRepository<Comment> commentRepository,
            IGenericRepository<News> newsRepository,
            IUnitOfWork unitOfWork,
            IValidator<Comment> validator
        ) : ICommentService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateCommentDto createCommentDto)
        {
            var comment = createCommentDto.Adapt<Comment>();
            var validationResult = await validator.ValidateAsync(comment);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await newsRepository.GetByIdAsync(comment.NewsId) is null)
            {
                return BaseResult<object>.Fail("News not found.", ErrorType.NotFound);
            }

            if (comment.ParentCommentId is { } parentCommentId)
            {
                var parent = await commentRepository.GetByIdAsync(parentCommentId);

                if (parent is null)
                {
                    return BaseResult<object>.Fail("Parent comment not found.", ErrorType.NotFound);
                }

                // A reply must belong to the same news as its parent.
                if (parent.NewsId != comment.NewsId)
                {
                    return BaseResult<object>.Fail("Üst yorum bu habere ait değil.");
                }

                // Only one level of replies: GetAllAsync lists top-level comments with their direct replies.
                if (parent.ParentCommentId is not null)
                {
                    return BaseResult<object>.Fail("Bir yanıta yanıt verilemez.");
                }
            }

            await commentRepository.CreateAsync(comment);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var comment = await commentRepository.GetByIdAsync(id);
            if (comment is null)
            {
                return BaseResult<object>.Fail("Comment not found.", ErrorType.NotFound);
            }

            // Cascade the soft delete by hand (see TeamMemberService): replies first, then the comment.
            var replies = await commentRepository.GetQueryable().Where(x => x.ParentCommentId == id).ToListAsync();
            foreach (var reply in replies)
            {
                commentRepository.Delete(reply);
            }

            commentRepository.Delete(comment);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultCommentDto>>> GetAllAsync()
        {
            // Top-level comments only; their replies come nested through Include.
            var entities = await commentRepository.GetQueryable()
                .Where(x => x.ParentCommentId == null)
                .Include(x => x.Replies)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultCommentDto>>.Success(entities.Adapt<List<ResultCommentDto>>());
        }

        public async Task<BaseResult<List<ResultPublicCommentDto>>> GetByNewsIdAsync(Guid newsId)
        {
            if (await newsRepository.GetByIdAsync(newsId) is null)
            {
                return BaseResult<List<ResultPublicCommentDto>>.Fail("News not found.", ErrorType.NotFound);
            }

            // Top-level comments of this news; their replies come nested through Include.
            var entities = await commentRepository.GetQueryable()
                .Where(x => x.NewsId == newsId && x.ParentCommentId == null)
                .OrderBy(x => x.CreatedAt)
                .Include(x => x.Replies.OrderBy(r => r.CreatedAt))
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultPublicCommentDto>>.Success(entities.Adapt<List<ResultPublicCommentDto>>());
        }

        public async Task<BaseResult<ResultCommentDto>> GetByIdAsync(Guid id)
        {
            var comment = await commentRepository.GetQueryable()
                .Include(x => x.Replies)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (comment is null)
            {
                return BaseResult<ResultCommentDto>.Fail("Comment not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultCommentDto>.Success(comment.Adapt<ResultCommentDto>());
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateCommentDto updateCommentDto)
        {
            var comment = await commentRepository.GetByIdAsync(updateCommentDto.Id);

            if (comment is null)
            {
                return BaseResult<object>.Fail("Comment not found.", ErrorType.NotFound);
            }

            updateCommentDto.Adapt(comment);

            var validationResult = await validator.ValidateAsync(comment);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            commentRepository.Update(comment);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
