using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class ProjectCategoryValidator : AbstractValidator<ProjectCategory>
    {
        public ProjectCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Proje kategorisi adı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Proje kategorisi adı en fazla 100 karakter olmalıdır.");
        }
    }
}
