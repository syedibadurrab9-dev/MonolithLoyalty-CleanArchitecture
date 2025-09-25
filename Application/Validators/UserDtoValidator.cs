using FluentValidation;
using MonolithLoyaltyAbstract.Application.DTOs;

namespace MonolithLoyaltyAbstract.Application.Validators
{
    public class UserDtoValidator : AbstractValidator<UserDto>
    {
        public UserDtoValidator()
        {
            RuleFor(u => u.Name).NotEmpty().MaximumLength(100);
            RuleFor(u => u.Email).NotEmpty().EmailAddress();
        }
    }
}
