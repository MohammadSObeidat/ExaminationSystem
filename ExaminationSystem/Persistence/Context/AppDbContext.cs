using ExaminationSystem.Domain.Common;
using ExaminationSystem.Domain.Entities;
using ExaminationSystem.Domain.Entities.Attempt;
using ExaminationSystem.Domain.Entities.Catalog;
using ExaminationSystem.Domain.Entities.Identity;
using ExaminationSystem.Domain.Entities.QuestionBank;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace ExaminationSystem.Persistence.Context
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid> // DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Auditing
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        // Identity
        public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
        public DbSet<PasswordResetOtp> PasswordResetOtps => Set<PasswordResetOtp>();
        public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        // Catalog 
        public DbSet<Diploma> Diplomas => Set<Diploma>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Quiz> Quizzes => Set<Quiz>();

        // Question bank
        public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
        public DbSet<Option> Options => Set<Option>();

        // Attempt 
        public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
        public DbSet<AttemptQuestion> AttemptQuestions => Set<AttemptQuestion>();
        public DbSet<AttemptQuestionOption> AttemptQuestionOptions => Set<AttemptQuestionOption>();
        public DbSet<AttemptAnswer> AttemptAnswers => Set<AttemptAnswer>();


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplySoftDeletesAndAudit();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
            CancellationToken ct = default)
        {
            ApplySoftDeletesAndAudit();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
        }

        private void ApplySoftDeletesAndAudit()
        {
            var utcNow = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Deleted &&
                    entry.Entity is ISoftDeletableEntity softEntity)
                {
                    entry.State = EntityState.Unchanged;
                    softEntity.IsDeleted = true;
                    softEntity.DeletedAt ??= utcNow;
                    entry.Property(nameof(ISoftDeletableEntity.IsDeleted))
                        .IsModified = true;
                    entry.Property(nameof(ISoftDeletableEntity.DeletedAt))
                        .IsModified = true;

                    if (entry.Entity is IAuditableEntity deleted)
                    {
                        deleted.UpdatedAt = utcNow;
                        entry.Property(nameof(IAuditableEntity.UpdatedAt))
                            .IsModified = true;
                    }

                    continue;
                }

                if (entry.Entity is IAuditableEntity auditable)
                {
                    if (entry.State == EntityState.Added)
                    {
                        if (auditable.CreatedAt == default)
                        {
                            auditable.CreatedAt = utcNow;
                        }

                        auditable.UpdatedAt = utcNow;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        auditable.UpdatedAt = utcNow;
                    }
                }
                else if (entry.Entity is ApplicationUser user)
                {
                    if (entry.State == EntityState.Added)
                    {
                        if (user.CreatedAt == default)
                        {
                            user.CreatedAt = utcNow;
                        }

                        user.UpdatedAt = utcNow;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        user.UpdatedAt = utcNow;
                    }
                }
            }
        }
    }
}
