using FluentValidation;
using NoteVault.BLL.Constants;
using NoteVault.BLL.DTOs.Tags;

namespace NoteVault.BLL.Validators
{
    public class TagCreateDtoValidator : AbstractValidator<TagCreateDto>
    {
        public TagCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(ValidationConstants.Tag.MaxNameLength);
        }
    }
}
