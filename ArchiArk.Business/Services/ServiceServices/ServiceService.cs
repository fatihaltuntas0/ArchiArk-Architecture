using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ServiceDTOs;
using ArchiArk.DataAccess.Repositories;
using ArchiArk.DataAccess.UOW;
using ArchiArk.Entity.Entities;
using FluentValidation;
using Mapster;

namespace ArchiArk.Business.Services.ServiceServices
{
    public class ServiceService(
            IGenericRepository<Service> serviceRepository,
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
