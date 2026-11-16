using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class ContactInfoValidator : AbstractValidator<ContactInfo>
    {
        public ContactInfoValidator()
        {
            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası boş bırakılamaz.")
                .Matches(@"^\+?[0-9\s\-()]{10,20}$").WithMessage("Geçerli bir telefon numarası girin.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta girin.")
                .MaximumLength(150).WithMessage("E-posta en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Adres boş bırakılamaz.")
                .MaximumLength(300).WithMessage("Adres en fazla 300 karakter olmalıdır.");

            RuleFor(x => x.FooterAbout)
                .NotEmpty().WithMessage("Alt bilgi metni boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Alt bilgi metni en fazla 500 karakter olmalıdır.");
        }
    }
}
