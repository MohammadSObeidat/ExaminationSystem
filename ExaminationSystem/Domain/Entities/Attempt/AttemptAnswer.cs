using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.Attempt
{
    public sealed class AttemptAnswer : AuditableEntity<int>
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid? SelectedOptionId { get; set; }
        public bool? IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; }

        public QuizAttempt Attempt { get; set; } = null!;
        public AttemptQuestion AttemptQuestion { get; set; } = null!;
        public AttemptQuestionOption? SelectedSnapshotOption { get; set; }
    }
}
