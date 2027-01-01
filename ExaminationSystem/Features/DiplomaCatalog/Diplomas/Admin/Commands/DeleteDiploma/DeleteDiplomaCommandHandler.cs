using ExaminationSystem.Common.Results;
using ExaminationSystem.Domain.Entities.Catalog;
using ExaminationSystem.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.DeleteDiploma
{
    public sealed class DeleteDiplomaCommandHandler : IRequestHandler<DeleteDiplomaCommand, Result>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepository;

        public DeleteDiplomaCommandHandler(IGenericRepository<Diploma> diplomaRepository)
        {
            _diplomaRepository = diplomaRepository;
        }

        public async Task<Result> Handle(DeleteDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diploma = await _diplomaRepository.GetAll(tracking: true)
                .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (diploma is null)
            {
                return Result.Failure(ErrorType.NotFound, new Dictionary<string, string[]>
                {
                    ["Id"] = new[] { "Diploma not found." }
                });
            }

            var hasActiveEnrollments = await _diplomaRepository.IsExistAsync(
                d => d.Id == diploma.Id && d.Enrollments.Any());

            if (hasActiveEnrollments)
            {
                return Result.Failure(ErrorType.Conflict, new Dictionary<string, string[]>
                {
                    ["Id"] = new[] { "Cannot delete a diploma that has active enrollments." }
                });
            }

            _diplomaRepository.Delete(diploma);

            await _diplomaRepository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
