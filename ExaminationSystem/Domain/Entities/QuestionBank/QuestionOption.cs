using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.QuestionBank
{
    public sealed class QuestionOption : IAuditableEntity, ISoftDeletableEntity
    {
        public Guid QuestionId { get; set; }
        public Guid OptionId { get; set; }
        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public bool IsDeleted { get; set; }

        public Question Question { get; set; } = null!;
        public Option Option { get; set; } = null!;
    }
}
