using ArchiArk.Business.DTOs.UserDTOs;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordDtoValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Mevcut şifre boş bırakılamaz.");

            // Complexity (digit, upper/lower case, symbol) is enforced by Identity's own password options.
            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Yeni şifre boş bırakılamaz.")
                .MinimumLength(8).WithMessage("Yeni şifre en az 8 karakter olmalıdır.")
                .MaximumLength(128).WithMessage("Yeni şifre en fazla 128 karakter olmalıdır.")
                .NotEqual(x => x.CurrentPassword).WithMessage("Yeni şifre mevcut şifreyle aynı olamaz.");
        }
    }
}
