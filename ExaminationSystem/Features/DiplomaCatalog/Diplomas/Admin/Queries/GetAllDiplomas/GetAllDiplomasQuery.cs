using ExaminationSystem.Common.Results;
using ExaminationSystem.DTOs.Diploma;
using MediatR;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Queries.GetAllDiplomas
{
    public sealed record GetAllDiplomasQuery : IRequest<Result<IEnumerable<DiplomaDto>>>;
}
