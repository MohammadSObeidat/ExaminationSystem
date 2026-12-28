using FluentValidation;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.CreateDiploma
{
    public sealed class CreateDiplomaCommandValidator : AbstractValidator<CreateDiplomaCommand>
    {
        public CreateDiplomaCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Diploma title is required.")
                .MaximumLength(200).WithMessage("Diploma title must not exceed 200 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");
        }
    }
}
