using ArchiArk.WebUI.DTOs.Enums;

namespace ArchiArk.WebUI.DTOs.AboutUsDTOs
{
    public class ResultAboutUsDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public AboutSection Section { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
