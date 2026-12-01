using ArchiArk.Business.DTOs.Common;
using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ProjectDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.ProjectServices
{
    public class ProjectService(
            IGenericRepository<Project> projectRepository,
            IGenericRepository<ProjectCategory> projectCategoryRepository,
            IGenericRepository<Service> serviceRepository,
            IUnitOfWork unitOfWork,
            IValidator<Project> validator
        ) : IProjectService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateProjectDto createProjectDto)
        {
            var project = createProjectDto.Adapt<Project>();
            var validationResult = await validator.ValidateAsync(project);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await projectCategoryRepository.GetByIdAsync(project.ProjectCategoryId) is null)
            {
                return BaseResult<object>.Fail("Project category not found.", ErrorType.NotFound);
            }

            var services = await FindServicesAsync(createProjectDto.ServiceIds);
            if (services is null)
            {
                return BaseResult<object>.Fail("Geçersiz hizmet.");
            }

            project.Services = services;
            await projectRepository.CreateAsync(project);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var project = await projectRepository.GetByIdAsync(id);
            if (project is null)
            {
                return BaseResult<object>.Fail("Project not found.", ErrorType.NotFound);
            }

            projectRepository.Delete(project);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultProjectDto>>> GetAllAsync()
        {
            var entities = await projectRepository.GetQueryable()
                .Include(x => x.ProjectCategory)
                .Include(x => x.Services)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultProjectDto>>.Success(entities.Adapt<List<ResultProjectDto>>());
        }

        public async Task<BaseResult<List<ResultProjectDto>>> GetFilteredAsync(ProjectFilterDto filter)
        {
            var take = Math.Clamp(filter.Take ?? 12, 1, 50);

            var entities = await BuildFilteredQuery(filter)
                .Take(take)
                .Include(x => x.ProjectCategory)
                .Include(x => x.Services)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultProjectDto>>.Success(entities.Adapt<List<ResultProjectDto>>());
        }

        public async Task<BaseResult<PagedResultDto<ResultProjectDto>>> GetFilteredPagedAsync(ProjectFilterDto filter)
        {
            var page = Math.Max(filter.Page ?? 1, 1);
            var pageSize = Math.Clamp(filter.PageSize ?? 9, 1, 50);

            var query = BuildFilteredQuery(filter);
            var totalCount = await query.CountAsync();

            var entities = await query
                .Skip((int)Math.Min((long)(page - 1) * pageSize, int.MaxValue))
                .Take(pageSize)
                .Include(x => x.ProjectCategory)
                .Include(x => x.Services)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<PagedResultDto<ResultProjectDto>>.Success(new PagedResultDto<ResultProjectDto>
            {
                Items = entities.Adapt<List<ResultProjectDto>>(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        // Shared filter + ordering of the filtered lists (plain and paged)
        private IQueryable<Project> BuildFilteredQuery(ProjectFilterDto filter)
        {
            var query = projectRepository.GetQueryable();

            if (filter.ProjectCategoryId is { } categoryId)
            {
                query = query.Where(x => x.ProjectCategoryId == categoryId);
            }

            if (filter.ExcludeId is { } excludeId)
            {
                query = query.Where(x => x.Id != excludeId);
            }

            if (filter.ServiceId is { } serviceId)
            {
                query = query.Where(x => x.Services.Any(s => s.Id == serviceId));
            }

            return query.OrderByDescending(x => x.StartDate).ThenBy(x => x.Id);
        }

        public async Task<BaseResult<ResultProjectDto>> GetByIdAsync(Guid id)
        {
            var project = await projectRepository.GetQueryable()
                .Include(x => x.ProjectCategory)
                .Include(x => x.Services)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (project is null)
            {
                return BaseResult<ResultProjectDto>.Fail("Project not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultProjectDto>.Success(project.Adapt<ResultProjectDto>());
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateProjectDto updateProjectDto)
        {
            // Load with the Services collection: the tracked instance is what we edit below.
            var project = await projectRepository.GetQueryable()
                .Include(x => x.Services)
                .FirstOrDefaultAsync(x => x.Id == updateProjectDto.Id);

            if (project is null)
            {
                return BaseResult<object>.Fail("Project not found.", ErrorType.NotFound);
            }

            updateProjectDto.Adapt(project);

            var validationResult = await validator.ValidateAsync(project);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            if (await projectCategoryRepository.GetByIdAsync(project.ProjectCategoryId) is null)
            {
                return BaseResult<object>.Fail("Project category not found.", ErrorType.NotFound);
            }

            var services = await FindServicesAsync(updateProjectDto.ServiceIds);
            if (services is null)
            {
                return BaseResult<object>.Fail("Geçersiz hizmet.");
            }

            // Replace the whole collection with the requested items (an empty list clears it).
            project.Services.Clear();
            foreach (var service in services)
            {
                project.Services.Add(service);
            }

            projectRepository.Update(project);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }

        // Returns null when any id is unknown (or soft-deleted); duplicates in the request are ignored.
        private async Task<List<Service>?> FindServicesAsync(List<Guid>? ids)
        {
            var distinctIds = (ids ?? []).Distinct().ToList();
            var found = await serviceRepository.GetQueryable().Where(x => distinctIds.Contains(x.Id)).ToListAsync();

            return found.Count == distinctIds.Count ? found : null;
        }
    }
}
