using ExaminationSystem.Domain.Common;
using ExaminationSystem.Domain.Entities.Attempt;
using ExaminationSystem.Domain.Entities.QuestionBank;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Domain.Entities.Catalog
{
    public sealed class Quiz : AuditableEntity<Guid>
    {
        public Guid DiplomaId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Instructions { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DurationMinutes { get; set; }
        public decimal PassScore { get; set; }
        public int? MaxAttempts { get; set; }
        public QuizStatus Status { get; set; }
        public DateTime? PublishedAt { get; set; }

        public Diploma Diploma { get; set; } = null!;

        public ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    }
}
