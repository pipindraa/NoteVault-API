using FluentValidation;
using NoteVault.BLL.Constants;
using NoteVault.BLL.DTOs.Auth;

namespace NoteVault.BLL.Validators
{
    public class UserLoginDtoValidator : AbstractValidator<UserLoginDto>
    {        
        public UserLoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(ValidationConstants.User.MaxEmailLength);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(ValidationConstants.User.MinPasswordLength)
                .MaximumLength(ValidationConstants.User.MaxPasswordLength);
        }
    }
}
