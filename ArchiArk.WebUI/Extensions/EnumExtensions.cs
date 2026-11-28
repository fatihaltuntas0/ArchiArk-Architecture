using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ArchiArk.WebUI.Extensions
{
    public static class EnumExtensions
    {
        // Returns [Display(Name = "...")] if present, otherwise the enum name (for Turkish labels in lists).
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<DisplayAttribute>()?.Name ?? value.ToString();
        }
    }
}
