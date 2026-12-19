namespace ExaminationSystem.Domain.Common
{
    public interface ISoftDeletable
    {
        DateTime? DeletedAt { get; set; }
        string? DeletedBy { get; set; }
        bool IsDeleted { get; set; }
    }
}
