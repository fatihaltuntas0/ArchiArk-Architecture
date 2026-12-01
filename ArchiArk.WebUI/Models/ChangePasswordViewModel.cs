namespace ArchiArk.WebUI.Models
{
    // The confirmation field exists only in the form; the API receives CurrentPassword + NewPassword
    public class ChangePasswordViewModel
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
