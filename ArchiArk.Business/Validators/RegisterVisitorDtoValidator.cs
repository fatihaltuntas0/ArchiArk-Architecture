using ArchiArk.Business.DTOs.UserDTOs;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class RegisterVisitorDtoValidator : AbstractValidator<RegisterVisitorDto>
    {
        public RegisterVisitorDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad boş bırakılamaz.")
                .Length(2, 40).WithMessage("Ad 2 ile 40 karakter arasında olmalıdır.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad boş bırakılamaz.")
                .Length(2, 40).WithMessage("Soyad 2 ile 40 karakter arasında olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .MaximumLength(150).WithMessage("E-posta adresi en fazla 150 karakter olmalıdır.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.");

            // Complexity (digit, upper/lower case, symbol) is enforced by Identity's own password options.
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre boş bırakılamaz.")
                .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalıdır.")
                .MaximumLength(128).WithMessage("Şifre en fazla 128 karakter olmalıdır.");
        }
    }
}
