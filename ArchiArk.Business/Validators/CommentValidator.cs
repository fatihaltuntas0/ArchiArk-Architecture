using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class CommentValidator : AbstractValidator<Comment>
    {
        public CommentValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad Soyad boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Ad Soyad en az 3 karakter olmalıdır.")
                .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.Message)
                .NotEmpty().WithMessage("Yorum boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Yorum en az 3 karakter olmalıdır.")
                .MaximumLength(1000).WithMessage("Yorum en fazla 1000 karakter olmalıdır.");

            RuleFor(x => x.NewsId)
                .NotEmpty().WithMessage("Haber seçilmelidir.");
            RuleFor(x => x.Website)
                .MaximumLength(300).WithMessage("Web sitesi en fazla 300 karakter olmalıdır.")
                .MustBeAbsoluteUrl()
                .When(x => !string.IsNullOrWhiteSpace(x.Website));
        }
    }
}
