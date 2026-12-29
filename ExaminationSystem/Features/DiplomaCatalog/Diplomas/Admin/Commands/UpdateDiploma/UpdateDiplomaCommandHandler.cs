using ExaminationSystem.Common.Results;
using ExaminationSystem.Domain.Entities.Catalog;
using ExaminationSystem.Persistence.DataAccess;
using MediatR;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.UpdateDiploma
{
    public sealed class UpdateDiplomaCommandHandler : IRequestHandler<UpdateDiplomaCommand, Result>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepository;

        public UpdateDiplomaCommandHandler(IGenericRepository<Diploma> diplomaRepository)
        {
            _diplomaRepository = diplomaRepository;
        }

        public async Task<Result> Handle(UpdateDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diploma = await _diplomaRepository.GetByIdAsync([request.Id]);

            if (diploma is null)
            {
                return Result.Failure(ErrorType.NotFound, new Dictionary<string, string[]>
                {
                    ["Id"] = new[] { "Diploma not found." }
                });
            }

            var titleExists = await _diplomaRepository
                .IsExistAsync(d => d.Title == request.Title && d.Id != request.Id, cancellationToken);

            if (titleExists)
            {
                return Result.Failure(ErrorType.Conflict, new Dictionary<string, string[]>
                {
                    ["Title"] = new[] { "A diploma with this title already exists." }
                });
            }

            diploma.Title = request.Title ?? diploma.Title;
            diploma.Description = request.Description ?? diploma.Description;

            await _diplomaRepository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
