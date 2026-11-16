using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ProjectCategoryDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.ProjectCategoryServices
{
    public class ProjectCategoryService(
            IGenericRepository<ProjectCategory> projectCategoryRepository,
            IGenericRepository<Project> projectRepository,
            IUnitOfWork unitOfWork,
            IValidator<ProjectCategory> validator
        ) : IProjectCategoryService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateProjectCategoryDto createProjectCategoryDto)
        {
            var projectCategory = createProjectCategoryDto.Adapt<ProjectCategory>();
            var validationResult = await validator.ValidateAsync(projectCategory);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await projectCategoryRepository.GetQueryable().AnyAsync(x => x.Name == projectCategory.Name))
            {
                return BaseResult<object>.Fail("Bu isimde bir proje kategorisi zaten var.", ErrorType.Conflict);
            }

            await projectCategoryRepository.CreateAsync(projectCategory);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var projectCategory = await projectCategoryRepository.GetByIdAsync(id);
            if (projectCategory is null)
            {
                return BaseResult<object>.Fail("Project category not found.", ErrorType.NotFound);
            }

            // A project category that is still used can not be deleted (soft-deleted projects do not count).
            if (await projectRepository.GetQueryable().AnyAsync(x => x.ProjectCategoryId == id))
            {
                return BaseResult<object>.Fail("Bu proje kategorisine bağlı projeler olduğu için silinemez.", ErrorType.Conflict);
            }

            projectCategoryRepository.Delete(projectCategory);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultProjectCategoryDto>>> GetAllAsync()
        {
            var entities = await projectCategoryRepository.GetAllAsync();
            var mapped = entities.Adapt<List<ResultProjectCategoryDto>>();

            return BaseResult<List<ResultProjectCategoryDto>>.Success(mapped);
        }

        public async Task<BaseResult<ResultProjectCategoryDto>> GetByIdAsync(Guid id)
        {
            var projectCategory = await projectCategoryRepository.GetByIdAsync(id);

            if (projectCategory is null)
            {
                return BaseResult<ResultProjectCategoryDto>.Fail("Project category not found.", ErrorType.NotFound);
            }

            var mapped = projectCategory.Adapt<ResultProjectCategoryDto>();

            return BaseResult<ResultProjectCategoryDto>.Success(mapped);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateProjectCategoryDto updateProjectCategoryDto)
        {
            var projectCategory = await projectCategoryRepository.GetByIdAsync(updateProjectCategoryDto.Id);

            if (projectCategory is null)
            {
                return BaseResult<object>.Fail("Project category not found.", ErrorType.NotFound);
            }

            updateProjectCategoryDto.Adapt(projectCategory);

            var validationResult = await validator.ValidateAsync(projectCategory);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await projectCategoryRepository.GetQueryable().AnyAsync(x => x.Name == projectCategory.Name && x.Id != projectCategory.Id))
            {
                return BaseResult<object>.Fail("Bu isimde bir proje kategorisi zaten var.", ErrorType.Conflict);
            }

            projectCategoryRepository.Update(projectCategory);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
