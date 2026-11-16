using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class ProjectValidator : AbstractValidator<Project>
    {
        public ProjectValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Başlık boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Başlık en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.ShortDescription)
                .NotEmpty().WithMessage("Kısa açıklama boş bırakılamaz.")
                .MaximumLength(300).WithMessage("Kısa açıklama en fazla 300 karakter olmalıdır.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(5000).WithMessage("Açıklama en fazla 5000 karakter olmalıdır.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Görsel adresi boş bırakılamaz.")
                .MustBeUrlOrPath();

            RuleFor(x => x.ClientName)
                .NotEmpty().WithMessage("Müşteri adı boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Müşteri adı en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.StartDate)
                .NotEqual(default(DateTime)).WithMessage("Başlangıç tarihi girilmelidir.");

            RuleFor(x => x.EndDate)
                .Must((x, endDate) => endDate!.Value >= x.StartDate)
                .When(x => x.EndDate.HasValue)
                .WithMessage("Bitiş tarihi başlangıç tarihinden önce olamaz.");

            RuleFor(x => x.WebsiteUrl)
                .MustBeAbsoluteUrl()
                .When(x => !string.IsNullOrWhiteSpace(x.WebsiteUrl));

            RuleFor(x => x.ProjectCategoryId)
                .NotEmpty().WithMessage("Proje kategorisi seçilmelidir.");
        }
    }
}
