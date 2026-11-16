using ArchiArk.Business.Base;
using ArchiArk.Entity.Entities.Enums;

namespace ArchiArk.Business.DTOs.AboutUsDTOs
{
    public class ResultAboutUsDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public AboutSection Section { get; set; }
    }
}
