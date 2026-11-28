namespace ArchiArk.WebUI.DTOs.TestimonialDTOs
{
    public class ResultTestimonialDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
