using ExaminationSystem.Domain.Common;
using ExaminationSystem.Domain.Entities.QuestionBank;

namespace ExaminationSystem.Domain.Entities.Attempt
{
    public sealed class AttemptQuestionOption : IAuditableEntity
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid OptionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public AttemptQuestion AttemptQuestion { get; set; } = null!;
        public Option Option { get; set; } = null!;

        public ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new List<AttemptAnswer>();
    }
}
