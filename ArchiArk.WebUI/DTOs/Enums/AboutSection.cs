using System.ComponentModel.DataAnnotations;

namespace ArchiArk.WebUI.DTOs.Enums
{
    // Sıra/değerler API'deki enum ile aynı olmalı (JSON'da sayı olarak taşınır).
    public enum AboutSection
    {
        [Display(Name = "Anasayfa - Tanıtım")]
        HomeIntro,
        [Display(Name = "Anasayfa - Modern Yaklaşım")]
        HomeModern,
        [Display(Name = "Hakkımızda - Tanıtım")]
        AboutIntro,
        [Display(Name = "Projeler - Taahhüt")]
        ProjectsCommitment
    }
}
