using ArchiArk.WebUI.Base;

namespace ArchiArk.WebUI.Services.Base
{
    public interface ICrudService<TResult, TCreate, TUpdate>
    {
        Task<BaseResult<List<TResult>>> GetAllAsync();
        Task<BaseResult<TUpdate>> GetByIdAsync(Guid id);
        Task<BaseResult<object>> CreateAsync(TCreate dto);
        Task<BaseResult<object>> UpdateAsync(TUpdate dto);
        Task<BaseResult<object>> DeleteAsync(Guid id);
    }
}
