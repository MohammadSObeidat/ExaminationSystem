using ExaminationSystem.Domain.Common;
using ExaminationSystem.Domain.Entities.Identity;

namespace ExaminationSystem.Domain.Entities.Catalog
{
    public sealed class Enrollment : AuditableEntity<int>
    {
        public Guid StudentId { get; set; }
        public Guid DiplomaId { get; set; }
        public DateTime EnrolledAt { get; set; }

        public ApplicationUser Student { get; set; } = null!;
        public Diploma Diploma { get; set; } = null!;
    }
}
