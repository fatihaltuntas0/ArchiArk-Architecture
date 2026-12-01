using System.ComponentModel.DataAnnotations;

namespace ArchiArk.WebUI.DTOs.Enums
{
    // Sıra/değerler API'deki enum ile aynı olmalı (JSON'da sayı olarak taşınır).
    public enum BannerPage
    {
        [Display(Name = "Anasayfa")]
        Home,
        [Display(Name = "Hakkımızda")]
        About,
        [Display(Name = "Hizmetler")]
        Services,
        [Display(Name = "Projeler")]
        Projects,
        [Display(Name = "İletişim")]
        Contact,
        [Display(Name = "Haberler")]
        News
    }
}
