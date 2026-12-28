namespace ExaminationSystem.DTOs.Diploma
{
    public sealed class CreateDiplomaRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
