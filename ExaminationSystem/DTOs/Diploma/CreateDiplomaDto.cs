namespace ExaminationSystem.DTOs.Diploma
{
    public sealed class CreateDiplomaDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
