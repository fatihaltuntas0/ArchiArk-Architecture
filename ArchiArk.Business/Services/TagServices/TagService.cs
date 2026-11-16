using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TagDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.TagServices
{
    public class TagService(
            IGenericRepository<Tag> tagRepository,
            IGenericRepository<News> newsRepository,
            IUnitOfWork unitOfWork,
            IValidator<Tag> validator
        ) : ITagService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateTagDto createTagDto)
        {
            var tag = createTagDto.Adapt<Tag>();
            var validationResult = await validator.ValidateAsync(tag);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await tagRepository.GetQueryable().AnyAsync(x => x.Name == tag.Name))
            {
                return BaseResult<object>.Fail("Bu isimde bir etiket zaten var.", ErrorType.Conflict);
            }

            await tagRepository.CreateAsync(tag);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var tag = await tagRepository.GetByIdAsync(id);
            if (tag is null)
            {
                return BaseResult<object>.Fail("Tag not found.", ErrorType.NotFound);
            }

            // A tag that is still used by a news can not be deleted (soft-deleted news do not count).
            if (await newsRepository.GetQueryable().AnyAsync(x => x.Tags.Any(t => t.Id == id)))
            {
                return BaseResult<object>.Fail("Bu etikete bağlı haberler olduğu için silinemez.", ErrorType.Conflict);
            }

            tagRepository.Delete(tag);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultTagDto>>> GetAllAsync()
        {
            var entities = await tagRepository.GetAllAsync();
            var mapped = entities.Adapt<List<ResultTagDto>>();

            return BaseResult<List<ResultTagDto>>.Success(mapped);
        }

        public async Task<BaseResult<ResultTagDto>> GetByIdAsync(Guid id)
        {
            var tag = await tagRepository.GetByIdAsync(id);

            if (tag is null)
            {
                return BaseResult<ResultTagDto>.Fail("Tag not found.", ErrorType.NotFound);
            }

            var mapped = tag.Adapt<ResultTagDto>();

            return BaseResult<ResultTagDto>.Success(mapped);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateTagDto updateTagDto)
        {
            var tag = await tagRepository.GetByIdAsync(updateTagDto.Id);

            if (tag is null)
            {
                return BaseResult<object>.Fail("Tag not found.", ErrorType.NotFound);
            }

            updateTagDto.Adapt(tag);

            var validationResult = await validator.ValidateAsync(tag);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await tagRepository.GetQueryable().AnyAsync(x => x.Name == tag.Name && x.Id != tag.Id))
            {
                return BaseResult<object>.Fail("Bu isimde bir etiket zaten var.", ErrorType.Conflict);
            }

            tagRepository.Update(tag);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
