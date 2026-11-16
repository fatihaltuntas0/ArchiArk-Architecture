using ArchiArk.Entity.Entities.Enums;

namespace ArchiArk.Business.DTOs.AboutUsDTOs
{
    public class UpdateAboutUsDto 
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public AboutSection Section { get; set; }
    }
}
