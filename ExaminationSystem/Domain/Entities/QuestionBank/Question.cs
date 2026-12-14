using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.QuestionBank
{
    public sealed class Question : AuditableEntity<Guid>
    {
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }

        public ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
        public ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
    }
}
