namespace ExaminationSystem.Domain.Common
{
    public abstract class AuditableEntity<TKey> : BaseEntity<TKey>, IAuditableEntity, ISoftDeletable 
        where TKey : struct
    {
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}
