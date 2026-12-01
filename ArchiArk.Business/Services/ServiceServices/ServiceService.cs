using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ServiceDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.Business.Services.ServiceServices
{
    public class ServiceService(
            IGenericRepository<Service> serviceRepository,
            IGenericRepository<Project> projectRepository,
            IUnitOfWork unitOfWork,
            IValidator<Service> validator
        ) : IServiceService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateServiceDto createServiceDto)
        {
            var service = createServiceDto.Adapt<Service>();
            var validationResult = await validator.ValidateAsync(service);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await serviceRepository.CreateAsync(service);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Create failed.");
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var service = await serviceRepository.GetByIdAsync(id);
            if (service is null)
            {
                return BaseResult<object>.Fail("Service not found.", ErrorType.NotFound);
            }

            // A service that is still used by a project can not be deleted (soft-deleted projects do not count).
            if (await projectRepository.GetQueryable().AnyAsync(x => x.Services.Any(s => s.Id == id)))
            {
                return BaseResult<object>.Fail("Bu hizmete bağlı projeler olduğu için silinemez.", ErrorType.Conflict);
            }

            serviceRepository.Delete(service);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Delete failed.");
        }

        public async Task<BaseResult<List<ResultServiceDto>>> GetAllAsync()
        {
            var entities = await serviceRepository.GetAllAsync();
            var mapped = entities.Adapt<List<ResultServiceDto>>();

            return BaseResult<List<ResultServiceDto>>.Success(mapped);
        }

        public async Task<BaseResult<List<ResultServiceDto>>> GetActiveAsync()
        {
            var entities = await serviceRepository.GetQueryable()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return BaseResult<List<ResultServiceDto>>.Success(entities.Adapt<List<ResultServiceDto>>());
        }

        // Public detail: inactive services are treated as missing
        public async Task<BaseResult<ResultServiceDto>> GetActiveByIdAsync(Guid id)
        {
            var entity = await serviceRepository.GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

            if (entity is null)
            {
                return BaseResult<ResultServiceDto>.Fail("Service not found.", ErrorType.NotFound);
            }

            return BaseResult<ResultServiceDto>.Success(entity.Adapt<ResultServiceDto>());
        }

        public async Task<BaseResult<ResultServiceDto>> GetByIdAsync(Guid id)
        {
            var service = await serviceRepository.GetByIdAsync(id);

            if (service is null)
            {
                return BaseResult<ResultServiceDto>.Fail("Service not found.", ErrorType.NotFound);
            }

            var mapped = service.Adapt<ResultServiceDto>();

            return BaseResult<ResultServiceDto>.Success(mapped);
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateServiceDto updateServiceDto)
        {
            var service = await serviceRepository.GetByIdAsync(updateServiceDto.Id);

            if (service is null)
            {
                return BaseResult<object>.Fail("Service not found.", ErrorType.NotFound);
            }

            updateServiceDto.Adapt(service);

            var validationResult = await validator.ValidateAsync(service);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            serviceRepository.Update(service);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Fail("Update failed.");
        }
    }
}
