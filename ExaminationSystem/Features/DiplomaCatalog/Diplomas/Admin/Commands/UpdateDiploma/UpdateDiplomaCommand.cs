using ExaminationSystem.Common.Results;
using MediatR;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.UpdateDiploma
{
    public sealed record UpdateDiplomaCommand(Guid Id, string Title, string? Description) 
        : IRequest<Result>;
}
