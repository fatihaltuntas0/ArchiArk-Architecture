using ArchiArk.Business.DTOs.NewsDTOs;
using ArchiArk.Entity.Entities;
using Mapster;

namespace ArchiArk.Business.Mapping
{
    // Picked up by TypeAdapterConfig.GlobalSettings.Scan(...) in AddServicesExt.
    public class NewsMappingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<News, ResultNewsDto>()
                .Map(dest => dest.CategoryName, src => src.Category.Name)
                .Map(dest => dest.TagIds, src => src.Tags.Select(x => x.Id))
                .Map(dest => dest.TagNames, src => src.Tags.Select(x => x.Name));
        }
    }
}
