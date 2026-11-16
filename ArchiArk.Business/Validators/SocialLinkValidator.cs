using ArchiArk.Entity.Entities;
using FluentValidation;

namespace ArchiArk.Business.Validators
{
    public class SocialLinkValidator : AbstractValidator<SocialLink>
    {
        public SocialLinkValidator()
        {
            RuleFor(x => x.Platform)
                .IsInEnum().WithMessage("Geçerli bir sosyal medya platformu seçin.");

            RuleFor(x => x.Url)
                .NotEmpty().WithMessage("Bağlantı adresi boş bırakılamaz.")
                .MaximumLength(300).WithMessage("Bağlantı adresi en fazla 300 karakter olmalıdır.")
                .MustBeAbsoluteUrl();

            // Exactly one owner: a link belongs either to a team member or to the contact info.
            RuleFor(x => x.TeamMemberId)
                .Must((x, _) => x.TeamMemberId.HasValue != x.ContactInfoId.HasValue)
                .WithMessage("Sosyal link bir ekip üyesine veya iletişim bilgisine (yalnızca birine) bağlı olmalıdır.");
        }
    }
}
