using ArchiArk.WebUI.DTOs.AboutUsDTOs;

namespace ArchiArk.WebUI.Models
{
    // The two About blocks of the home page; either one may be missing (null)
    public class HomeAboutViewModel
    {
        public ResultAboutUsDto Intro { get; set; }
        public ResultAboutUsDto Modern { get; set; }
    }
}
