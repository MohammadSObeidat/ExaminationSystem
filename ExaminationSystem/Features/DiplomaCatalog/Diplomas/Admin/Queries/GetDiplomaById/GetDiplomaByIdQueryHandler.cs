using ExaminationSystem.Common.Results;
using ExaminationSystem.Domain.Entities.Catalog;
using ExaminationSystem.DTOs.Diploma;
using ExaminationSystem.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Queries.GetDiplomaById
{
    public sealed class GetDiplomaByIdQueryHandler
        : IRequestHandler<GetDiplomaByIdQuery, Result<DiplomaDetailsDto>>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepository;

        public GetDiplomaByIdQueryHandler(IGenericRepository<Diploma> diplomaRepository)
        {
            _diplomaRepository = diplomaRepository;
        }

        public async Task<Result<DiplomaDetailsDto>> Handle(GetDiplomaByIdQuery request, CancellationToken cancellationToken)
        {
            var diploma = await _diplomaRepository.GetAll()
                .Where(d => d.Id == request.Id)
                .Select(d => new DiplomaDetailsDto 
                {
                    Id = d.Id,
                    Title = d.Title,
                    Description = d.Description,
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (diploma is null)
            {
                return Result<DiplomaDetailsDto>.Failure(ErrorType.NotFound, new Dictionary<string, string[]>
                {
                    ["Id"] = new[] { "Diploma not found." }
                });
            }

            return Result<DiplomaDetailsDto>.Success(diploma);
        }
    }
}
