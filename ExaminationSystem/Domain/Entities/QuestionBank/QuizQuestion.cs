using ExaminationSystem.Domain.Common;
using ExaminationSystem.Domain.Entities.Catalog;

namespace ExaminationSystem.Domain.Entities.QuestionBank
{
    public sealed class QuizQuestion : IAuditableEntity, ISoftDeletableEntity
    {
        public Guid QuizId { get; set; }
        public Guid QuestionId { get; set; }
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public bool IsDeleted { get; set; }

        public Quiz Quiz { get; set; } = null!;
        public Question Question { get; set; } = null!;
    }
}
