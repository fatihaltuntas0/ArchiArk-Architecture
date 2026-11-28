using ArchiArk.WebUI.DTOs.Enums;

namespace ArchiArk.WebUI.DTOs.BannerDTOs
{
    public class ResultBannerDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public BannerPage Page { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string VideoUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
