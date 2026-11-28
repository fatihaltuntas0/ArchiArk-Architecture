using ArchiArk.WebUI.DTOs.Base;

namespace ArchiArk.WebUI.DTOs.TagDTOs
{
    public class UpdateTagDto : IHasId
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
