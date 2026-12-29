using ExaminationSystem.Common.Results;
using MediatR;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.DeleteDiploma
{
    public sealed record DeleteDiplomaCommand(Guid Id) : IRequest<Result>;
}
