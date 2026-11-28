using ArchiArk.WebUI.Base;
using ArchiArk.WebUI.DTOs.ProjectDTOs;
using ArchiArk.WebUI.Extensions;
using ArchiArk.WebUI.Services.FileServices;

namespace ArchiArk.WebUI.Services.ProjectServices
{
    public class ProjectService(HttpClient client, IFileService fileService) : IProjectService
    {
        public async Task<BaseResult<object>> CreateAsync(CreateProjectDto createProjectDto)
        {
            var imageResponse = await fileService.UploadFileAsync(createProjectDto.File);
            createProjectDto.ImageUrl = imageResponse.Data.ImageUrl;
            var response = await client.PostAsJsonAsync("projects", createProjectDto);
            return await response.ReadResultAsync();
        }

        public async Task<BaseResult<object>> DeleteAsync(Guid id)
        {
            var response = await client.DeleteAsync("projects/" + id);

            return await response.ReadBodyAsync<object>();
        }

        public async Task<BaseResult<List<ResultProjectDto>>> GetAllAsync()
        {
            var response = await client.GetAsync("projects");
            return await response.ReadBodyAsync<List<ResultProjectDto>>();
        }

        public async Task<BaseResult<UpdateProjectDto>> GetByIdAsync(Guid id)
        {
            var response = await client.GetAsync("projects/" + id);
            return await response.ReadBodyAsync<UpdateProjectDto>();
        }

        public async Task<BaseResult<object>> UpdateAsync(UpdateProjectDto updateProjectDto)
        {
            // If no new image is chosen, the existing ImageUrl posted by the form is kept
            if (updateProjectDto.File is not null && updateProjectDto.File.Length > 0)
            {
                var imageResponse = await fileService.UploadFileAsync(updateProjectDto.File);
                updateProjectDto.ImageUrl = imageResponse.Data.ImageUrl;
            }

            var response = await client.PutAsJsonAsync("projects", updateProjectDto);
            return await response.ReadResultAsync();
        }
    }
}
