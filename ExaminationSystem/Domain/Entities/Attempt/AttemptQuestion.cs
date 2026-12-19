using ExaminationSystem.Domain.Common;
using ExaminationSystem.Domain.Entities.QuestionBank;

namespace ExaminationSystem.Domain.Entities.Attempt
{
    public sealed class AttemptQuestion : IAuditableEntity
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public QuizAttempt Attempt { get; set; } = null!;
        public Question Question { get; set; } = null!; 

        public ICollection<AttemptQuestionOption> AttemptQuestionOption { get; set; } = new List<AttemptQuestionOption>();
        public AttemptAnswer? AttemptAnswer { get; set; }

    }
}
