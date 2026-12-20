using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities
{
    public sealed class AuditLog 
    {
        public Guid Id { get; set; }
        // Name of the entity that was changed (e.g., Product, Category, Order)
        public string EntityName { get; set; } = string.Empty;

        // Identifier of the entity on which the action occurred
        public string EntityId { get; set; } = string.Empty;

        // Type of operation performed (Create, Update, Delete)
        public string Action { get; set; } = string.Empty;

        // Values before the change (used for update/delete auditing)
        public string? OldValues { get; set; }

        // Values after the change (used for create/update auditing)
        public string? NewValues { get; set; }

        // User who performed the action
        public string? UserId { get; set; }

        // Time when the action occurred (stored in UTC)
        public DateTime Timestamp { get; set; }
    }
}
