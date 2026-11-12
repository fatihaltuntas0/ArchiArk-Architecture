using ArchiArk.Business.Base;

namespace ArchiArk.Business.DTOs.AboutDTOs
{
    public class ResultAboutUsDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
