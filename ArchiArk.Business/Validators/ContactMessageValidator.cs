using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class ContactMessageValidator : AbstractValidator<ContactMessage>
    {
        public ContactMessageValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad Soyad boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Ad Soyad en az 3 karakter olmalıdır.")
                .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası boş bırakılamaz.")
                .Matches(@"^\+?[0-9\s\-()]{10,20}$").WithMessage("Geçerli bir telefon numarası girin.");

            RuleFor(x => x.Subject)
                .NotEmpty().WithMessage("Konu boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Konu en az 3 karakter olmalıdır.")
                .MaximumLength(150).WithMessage("Konu en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.Message)
                .NotEmpty().WithMessage("Mesaj boş bırakılamaz.")
                .MinimumLength(10).WithMessage("Mesaj en az 10 karakter olmalıdır.")
                .MaximumLength(500).WithMessage("Mesaj en fazla 500 karakter olmalıdır.");
        }
    }
}
