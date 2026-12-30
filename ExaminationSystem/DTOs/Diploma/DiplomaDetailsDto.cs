namespace ExaminationSystem.DTOs.Diploma
{
    public sealed class DiplomaDetailsDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
    }
}
