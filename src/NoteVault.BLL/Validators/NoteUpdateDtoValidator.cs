using FluentValidation;
using NoteVault.BLL.Constants;
using NoteVault.BLL.DTOs.Notes;
using NoteVault.BLL.Interfaces;
using NoteVault.BLL.Validators.Extensions;
using NoteVault.DAL.Interfaces;

namespace NoteVault.BLL.Validators
{
    public class NoteUpdateDtoValidator : AbstractValidator<NoteUpdateDto>
    {
        public NoteUpdateDtoValidator(ITagRepository tagRepository, IUserContext userContext)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(ValidationConstants.Note.MaxNameLength);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(ValidationConstants.Note.MaxDescriptionLength);

            RuleFor(x => x.TagIds)
                .MustHaveUniqueElements()
                .MustBelongToCurrentUser(tagRepository, userContext);

            RuleForEach(x => x.TagIds)
                .NotEmpty()
                .WithErrorCode(ValidationErrorCodes.EmptyTagId);
        }
    }
}
