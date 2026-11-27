using FluentValidation;
using NoteVault.BLL.Constants;
using NoteVault.BLL.DTOs.Pagination;

namespace NoteVault.BLL.Validators
{
    public class PaginationRequestValidator : AbstractValidator<PaginationRequest>
    {
        public PaginationRequestValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(ValidationConstants.Pagination.MinPageNumber);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(ValidationConstants.Pagination.MinPageSize, ValidationConstants.Pagination.MaxPageSize);
        }
    }
}
