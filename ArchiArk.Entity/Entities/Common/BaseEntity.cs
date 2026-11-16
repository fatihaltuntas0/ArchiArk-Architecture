using System.Text.Json.Serialization;

namespace ArchiArk.Entity.Entities.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        [JsonIgnore]
        public bool IsDeleted { get; set; }
    }
}
