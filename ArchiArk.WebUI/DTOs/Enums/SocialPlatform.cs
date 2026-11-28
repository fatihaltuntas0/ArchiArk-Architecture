using System.ComponentModel.DataAnnotations;

namespace ArchiArk.WebUI.DTOs.Enums
{
    // Sıra/değerler API'deki enum ile aynı olmalı (JSON'da sayı olarak taşınır).
    public enum SocialPlatform
    {
        [Display(Name = "Facebook")]
        Facebook,
        [Display(Name = "X")]
        X,
        [Display(Name = "Instagram")]
        Instagram,
        [Display(Name = "Dribbble")]
        Dribbble,
        [Display(Name = "LinkedIn")]
        LinkedIn
    }
}
