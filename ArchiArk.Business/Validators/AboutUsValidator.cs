using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class AboutUsValidator : AbstractValidator<AboutUs>
    {
        public AboutUsValidator()
        {
            RuleFor(x => x.Section)
                .IsInEnum().WithMessage("Geçerli bir bölüm seçin.");
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Başlık boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Başlık en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(2000).WithMessage("Açıklama en fazla 2000 karakter olmalıdır.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Görsel adresi boş bırakılamaz.")
                .MustBeUrlOrPath();
        }
    }
}
