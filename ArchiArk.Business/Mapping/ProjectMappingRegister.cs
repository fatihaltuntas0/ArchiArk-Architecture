using ArchiArk.Business.DTOs.ProjectDTOs;
using ArchiArk.Entity.Entities;
using Mapster;

namespace ArchiArk.Business.Mapping
{
    // Picked up by TypeAdapterConfig.GlobalSettings.Scan(...) in AddServicesExt.
    public class ProjectMappingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Project, ResultProjectDto>()
                .Map(dest => dest.ProjectCategoryName, src => src.ProjectCategory.Name)
                .Map(dest => dest.ServiceIds, src => src.Services.Select(x => x.Id))
                .Map(dest => dest.ServiceTitles, src => src.Services.Select(x => x.Title));
        }
    }
}
