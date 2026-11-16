using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class BannerValidator : AbstractValidator<Banner>
    {
        public BannerValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Başlık boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Başlık en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olmalıdır.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Görsel adresi boş bırakılamaz.")
                .MustBeUrlOrPath();

            RuleFor(x => x.VideoUrl)
                .MustBeUrlOrPath()
                .When(x => !string.IsNullOrWhiteSpace(x.VideoUrl));

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Sıra numarası negatif olamaz.");
            RuleFor(x => x.Page)
                .IsInEnum().WithMessage("Geçerli bir sayfa seçin.");
        }
    }
}
