using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class NewsValidator : AbstractValidator<News>
    {
        public NewsValidator()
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

            RuleFor(x => x.PublishDate)
                .NotEqual(default(DateTime)).WithMessage("Yayın tarihi girilmelidir.");

            RuleFor(x => x.AuthorName)
                .NotEmpty().WithMessage("Yazar adı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Yazar adı en fazla 100 karakter olmalıdır.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Kategori seçilmelidir.");
        }
    }
}
