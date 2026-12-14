using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Domain.Entities.Identity
{
    public sealed class OtpCode : AuditableEntity<int>
    {
        public string Email { get; set; } = string.Empty;
        public string CodeHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public int AttemptCount { get; set; }
        public bool IsResend { get; set; }
    }
}
