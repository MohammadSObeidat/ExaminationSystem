using ExaminationSystem.Common.Results;
using ExaminationSystem.Domain.Entities.Catalog;
using ExaminationSystem.DTOs.Diploma;
using ExaminationSystem.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Queries.GetAllDiplomas
{
    public sealed class GetAllDiplomasQueryHandler
        : IRequestHandler<GetAllDiplomasQuery, Result<IEnumerable<DiplomaDto>>>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepository;

        public GetAllDiplomasQueryHandler(IGenericRepository<Diploma> diplomaRepository)
        {
            _diplomaRepository = diplomaRepository;
        }

        public async Task<Result<IEnumerable<DiplomaDto>>> Handle(GetAllDiplomasQuery request, CancellationToken cancellationToken)
        {
            var diplomas = await _diplomaRepository.GetAll()
                .OrderBy(d => d.Title)
                .Select(d => new DiplomaDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    Description = d.Description
                })
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<DiplomaDto>>.Success(diplomas);
        }
    }
}
