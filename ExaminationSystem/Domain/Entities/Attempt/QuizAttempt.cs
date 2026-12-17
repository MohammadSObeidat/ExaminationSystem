using ExaminationSystem.Domain.Common;
using ExaminationSystem.Domain.Entities.Catalog;
using ExaminationSystem.Domain.Entities.Identity;
using ExaminationSystem.Domain.Enums;

namespace ExaminationSystem.Domain.Entities.Attempt
{
    public sealed class QuizAttempt : AuditableEntity<Guid>
    {
        public Guid StudentId { get; set; }
        public Guid QuizId { get; set; }
        public AttemptStatus Status { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime Deadline { get; set; }
        public int NavigationVersion { get; set; }
        public int CurrentQuestionIndex { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public decimal? Score { get; set; }
        public bool? Passed { get; set; }
        public string QuizTitleSnapshot { get; set; } = string.Empty;
        public decimal PassScoreSnapshot { get; set; }

        public ApplicationUser Student { get; set; } = null!;
        public Quiz Quiz { get; set; } = null!;

        public ICollection<AttemptQuestion> AttemptQuestions { get; set; } = new List<AttemptQuestion>();
        public ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new List<AttemptAnswer>();
    }
}
