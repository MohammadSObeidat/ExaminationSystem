using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.Identity
{
    public sealed class PasswordResetOtp : AuditableEntity<int>
    {
        public Guid UserId { get; set; }
        public string CodeHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public int AttemptCount { get; set; }
        public bool IsUsed { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
