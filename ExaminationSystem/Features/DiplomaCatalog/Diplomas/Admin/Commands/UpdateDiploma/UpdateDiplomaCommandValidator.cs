using FluentValidation;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.UpdateDiploma
{
    public sealed class UpdateDiplomaValidator : AbstractValidator<UpdateDiplomaCommand>
    {
        public UpdateDiplomaValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");
        }
    }
}
