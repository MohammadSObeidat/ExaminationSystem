using ExaminationSystem.Common.Results;
using ExaminationSystem.DTOs.Diploma;
using MediatR;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Queries.GetDiplomaById
{
    public sealed record GetDiplomaByIdQuery(Guid Id) : IRequest<Result<DiplomaDetailsDto>>;
}
