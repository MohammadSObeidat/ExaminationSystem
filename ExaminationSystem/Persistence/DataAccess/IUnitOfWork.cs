namespace ExaminationSystem.Persistence.DataAccess
{
    public interface IUnitOfWork
    {
        Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action,
            CancellationToken ct = default);
    }
}
