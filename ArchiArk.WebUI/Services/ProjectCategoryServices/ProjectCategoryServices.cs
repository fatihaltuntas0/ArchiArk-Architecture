using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ProjectCategoryDTOs;
using ArchiArk.WebUI.Extensions;

namespace ArchiArk.WebUI.Services.ProjectCategoryServices
{
    public class ProjectCategoryServices(HttpClient client) : IProjectCategoryServices
    {
        public async Task<BaseResult<List<ResultProjectCategoryDto>>> GetAllAsync()
        {
            var response = await client.GetAsync("projectcategories");
            return await response.ReadBodyAsync<List<ResultProjectCategoryDto>>();
        }
    }
}
