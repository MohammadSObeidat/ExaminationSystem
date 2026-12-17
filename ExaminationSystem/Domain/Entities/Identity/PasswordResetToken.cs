using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.Identity
{
    public sealed class PasswordResetToken : AuditableEntity<int>
    {
        public Guid UserId { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
