using FluentValidation;
using MonolithLoyaltyAbstract.Application.DTOs;

namespace MonolithLoyaltyAbstract.Application.Validators
{
    public class WalletDtoValidator : AbstractValidator<WalletDto>
    {
        public WalletDtoValidator()
        {
            RuleFor(w => w.UserId).GreaterThan(0);
            RuleFor(w => w.Balance).GreaterThanOrEqualTo(0);
        }
    }
}
