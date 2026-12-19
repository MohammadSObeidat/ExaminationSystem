using ExaminationSystem.Persistence.Context;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Persistence.DataAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return _context.SaveChangesAsync(ct);
        }

        public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, 
            IsolationLevel isolationLevel = IsolationLevel.ReadCommitted, CancellationToken ct = default)
        {
            await using var transaction = await _context
                .Database.BeginTransactionAsync(isolationLevel, ct);

            try
            {
                await operation(ct);

                await _context.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
            }
            catch
            {
                _context.ChangeTracker.Clear();

                throw;
            }
        }
    }
}
