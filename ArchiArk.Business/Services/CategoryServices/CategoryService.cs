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

            categoryRepository.Delete(category);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultCategoryDto>>> GetAllAsync()
        {
            var entities = await categoryRepository.GetAllAsync();
            var mapped = entities.Adapt<List<ResultCategoryDto>>();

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
