using AutoMapper;
using ExaminationSystem.Common.Results;
using ExaminationSystem.Domain.Entities.Catalog;
using ExaminationSystem.Persistence.DataAccess;
using MediatR;

namespace ExaminationSystem.Features.DiplomaCatalog.Diplomas.Admin.Commands.CreateDiploma
{
    public sealed class CreateDiplomaCommandHandler : IRequestHandler<CreateDiplomaCommand, Result<Guid>>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepository;
        private readonly IMapper _mapper;

        public CreateDiplomaCommandHandler(IGenericRepository<Diploma> diplomaRepository, 
            IMapper mapper)
        {
            _diplomaRepository = diplomaRepository;
            _mapper = mapper;
        }

        public async Task<Result<Guid>> Handle(CreateDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diplomaExists = await _diplomaRepository
                .IsExistAsync(d => d.Title == request.Title, cancellationToken);

            if (diplomaExists)
            {
                return Result<Guid>.Failure(ErrorType.Conflict, new Dictionary<string, string[]>
                {
                    ["Title"] = new[] { "A diploma with this title already exists." }
                });
            }

            //var diploma = _mapper.Map<Diploma>(request);

            var diploma = new Diploma
            {
                Title = request.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim()
            };

            _diplomaRepository.Add(diploma);

            await _diplomaRepository.SaveChangesAsync();

            return Result<Guid>.Success(diploma.Id);
        }
    }
}
