using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.QuestionBank
{
    public sealed class Option : AuditableEntity<Guid>
    {
        public string Text { get; set; } = string.Empty;

        public ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
    }
}
