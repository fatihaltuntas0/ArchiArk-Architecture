using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class TestimonialValidator : AbstractValidator<Testimonial>
    {
        public TestimonialValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad Soyad boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Ad Soyad en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.JobTitle)
                .NotEmpty().WithMessage("Unvan boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Unvan en fazla 150 karakter olmalıdır.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Yorum boş bırakılamaz.")
                .MaximumLength(1000).WithMessage("Yorum en fazla 1000 karakter olmalıdır.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Görsel adresi boş bırakılamaz.")
                .MustBeUrlOrPath();

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Sıra numarası negatif olamaz.");
        }
    }
}
