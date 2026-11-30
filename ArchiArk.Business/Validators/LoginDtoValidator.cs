using ArchiArk.Business.DTOs.UserDTOs;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .MaximumLength(256).WithMessage("E-posta adresi en fazla 256 karakter olmalıdır.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre boş bırakılamaz.")
                .MaximumLength(128).WithMessage("Şifre en fazla 128 karakter olmalıdır.");
        }
    }
}
