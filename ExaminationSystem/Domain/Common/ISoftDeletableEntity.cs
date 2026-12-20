namespace ExaminationSystem.Domain.Common
{
    public interface ISoftDeletableEntity
    {
        DateTime? DeletedAt { get; set; }
        string? DeletedBy { get; set; }
        bool IsDeleted { get; set; }
    }
}
