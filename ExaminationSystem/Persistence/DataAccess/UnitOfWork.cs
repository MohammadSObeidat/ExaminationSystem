using ExaminationSystem.Persistence.Context;
using Microsoft.EntityFrameworkCore.Storage;

namespace ExaminationSystem.Persistence.DataAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;
        private int _depth = 0;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, 
            CancellationToken ct = default)
        {
            var isOuterTransaction = _depth == 0;

            if (isOuterTransaction)
            {
                _transaction = await _context.Database.BeginTransactionAsync(ct);
            }

            _depth++;

            try
            {
                await action(ct);

                if (isOuterTransaction)
                {
                    await _transaction.CommitAsync(ct);
                }
            }
            catch
            {
                if (isOuterTransaction)
                {
                    await _transaction.RollbackAsync();
                }
                throw;
            }
            finally
            {
                if (isOuterTransaction)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }

                _depth--;
            }
        }
    }
}
