using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.Catalog
{
    public sealed class Diploma : AuditableEntity<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Navigation properties 
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
