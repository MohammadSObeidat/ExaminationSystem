using ExaminationSystem.Domain.Common;
using System.Linq.Expressions;

namespace ExaminationSystem.Persistence.DataAccess
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        IQueryable<TEntity> GetAll(bool tracking = false);
        Task<TEntity?> GetByIdAsync(object[] keyValues);
        Task<bool> IsExistAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        void Add(TEntity entity);
        void AddRange(IEnumerable<TEntity> entities);
        void Update(TEntity entity);
        void SaveInclude(TEntity entity, params string[] includedProperties);
        void Delete(TEntity entity);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
