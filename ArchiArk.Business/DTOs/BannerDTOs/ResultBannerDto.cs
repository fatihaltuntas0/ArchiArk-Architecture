using ArchiArk.Business.Base;
using ArchiArk.Entity.Entities.Enums;

namespace ArchiArk.Business.DTOs.BannerDTOs
{
    public class ResultBannerDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string? VideoUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public BannerPage Page { get; set; }
    }
}
