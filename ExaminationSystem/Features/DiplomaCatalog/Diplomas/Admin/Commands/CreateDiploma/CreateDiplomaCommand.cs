using ExaminationSystem.Common.Results;
using ExaminationSystem.DTOs.Diploma;
using MediatR;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.CreateDiploma
{
    public sealed record CreateDiplomaCommand(string Title, string? Description) 
        : IRequest<Result<Guid>>;
}
