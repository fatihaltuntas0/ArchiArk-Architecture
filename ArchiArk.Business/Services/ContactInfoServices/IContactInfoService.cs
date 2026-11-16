using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.ContactInfoDTOs;

namespace ArchiArk.Business.Services.ContactInfoServices
{
    public interface IContactInfoService
    {
        Task<BaseResult<List<ResultContactInfoDto>>> GetAllAsync();
        Task<BaseResult<ResultContactInfoDto>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(CreateContactInfoDto createContactInfoDto);
        Task<BaseResult<object>> UpdateAsync(UpdateContactInfoDto updateContactInfoDto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
