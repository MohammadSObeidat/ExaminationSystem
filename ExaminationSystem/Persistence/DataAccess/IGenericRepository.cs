using ExaminationSystem.Domain.Common;

namespace ExaminationSystem.Persistence.DataAccess
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> GetAllAsync(bool tracking = false);
        Task<TEntity?> GetByIdAsync(object[] keyValues);
        void Add(TEntity entity);
        void AddRange(IEnumerable<TEntity> entities);
        void Update(TEntity entity);
        //void SaveInclude(TEntity entity, params string[] includedProperties);
        void Delete(TEntity entity);
    }
}
