using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.CategoryDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.CategoryServices
{
    public class CategoryService(
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<News> newsRepository,
            IUnitOfWork unitOfWork,
            IValidator<Category> validator
        ) : ICategoryService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            var category = createCategoryDto.Adapt<Category>();
            var validationResult = await validator.ValidateAsync(category);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await categoryRepository.GetQueryable().AnyAsync(x => x.Name == category.Name))
            {
                return BaseResult<object>.Fail("Bu isimde bir kategori zaten var.", ErrorType.Conflict);
            }

            await categoryRepository.CreateAsync(category);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var category = await categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return BaseResult<object>.Fail("Category not found.", ErrorType.NotFound);
            }

            // A category that is still used can not be deleted (soft-deleted newss do not count).
            if (await newsRepository.GetQueryable().AnyAsync(x => x.CategoryId == id))
            {
                return BaseResult<object>.Fail("Bu kategoriye bağlı haberler olduğu için silinemez.", ErrorType.Conflict);
            }

            categoryRepository.Delete(category);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync()
        {
            var entities = await categoryRepository.GetAllAsync();
            var mapped = entities.Adapt<List<ResultCategoryDto>>();

            // One grouped query for all counts (no N+1); categories without published news stay 0.
            var counts = await newsRepository.GetQueryable()
                .Where(x => x.PublishDate <= DateTime.Now)
                .GroupBy(x => x.CategoryId)
                .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CategoryId, x => x.Count);

            foreach (var item in mapped)
            {
                item.PublishedNewsCount = counts.GetValueOrDefault(item.Id);
            }

            return BaseResult<List<ResultCategoryDto>>.Success(mapped);
        }

        public async Task<BaseResult<ResultCategoryDto>> GetByIdAsync(Guid id)
        {
            var category = await categoryRepository.GetByIdAsync(id);

            if (category is null)
            {
                return BaseResult<ResultCategoryDto>.Fail("Category not found.", ErrorType.NotFound);
            }

            var mapped = category.Adapt<ResultCategoryDto>();

            return BaseResult<ResultCategoryDto>.Success(mapped);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateCategoryDto updateCategoryDto)
        {
            var category = await categoryRepository.GetByIdAsync(updateCategoryDto.Id);

            if (category is null)
            {
                return BaseResult<object>.Fail("Category not found.", ErrorType.NotFound);
            }

            updateCategoryDto.Adapt(category);

            var validationResult = await validator.ValidateAsync(category);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await categoryRepository.GetQueryable().AnyAsync(x => x.Name == category.Name && x.Id != category.Id))
            {
                return BaseResult<object>.Fail("Bu isimde bir kategori zaten var.", ErrorType.Conflict);
            }

            categoryRepository.Update(category);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
