using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.Identity
{
    public sealed class PasswordResetToken : AuditableEntity<int>
    {
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }

        public Guid UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
