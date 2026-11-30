using ArchiArk.WebUI.DTOs.ContactInfoDTOs;
using ArchiArk.WebUI.DTOs.ProjectCategoryDTOs;

namespace ArchiArk.WebUI.Services.SiteInfoServices
{
    // Layout data shared by every public page (navbar + footer).
    public class SiteInfoViewModel
    {
        public ResultContactInfoDto Contact { get; set; } = new();
        public List<ResultProjectCategoryDto> ProjectCategories { get; set; } = new();
    }

    public interface ISiteInfoProvider
    {
        Task<SiteInfoViewModel> GetAsync();
    }
}
