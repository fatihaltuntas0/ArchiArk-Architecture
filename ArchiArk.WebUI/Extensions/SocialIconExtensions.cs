using ArchiArk.WebUI.DTOs.Enums;

namespace ArchiArk.WebUI.Extensions
{
    public static class SocialIconExtensions
    {
        // Maps a platform to the template's icomoon class (shared by team and footer).
        public static string IconClass(this SocialPlatform platform) => platform switch
        {
            SocialPlatform.Facebook => "icon-facebook",
            SocialPlatform.X => "icon-twitter",
            SocialPlatform.Instagram => "icon-instagram",
            SocialPlatform.Dribbble => "icon-dribbble",
            SocialPlatform.LinkedIn => "icon-linkedin",
            _ => "icon-link"
        };
    }
}
