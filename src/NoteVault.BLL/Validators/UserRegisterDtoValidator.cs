using FluentValidation;
using NoteVault.BLL.Constants;
using NoteVault.BLL.DTOs.Auth;

namespace NoteVault.BLL.Validators
{
    public class UserRegisterDtoValidator : AbstractValidator<UserRegisterDto>
    {
        public UserRegisterDtoValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .MaximumLength(ValidationConstants.User.MaxUsernameLength);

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
