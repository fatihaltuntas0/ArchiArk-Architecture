using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class TagValidator : AbstractValidator<Tag>
    {
        public TagValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Etiket adı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Etiket adı en fazla 100 karakter olmalıdır.");
        }
    }
}
