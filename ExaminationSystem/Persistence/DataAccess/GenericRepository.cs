using ExaminationSystem.Domain.Common;
using ExaminationSystem.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace ExaminationSystem.Persistence.DataAccess
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<TEntity> GetAll(bool tracking = false)
        {
            var query = _context.Set<TEntity>();
            return tracking ? query : query.AsNoTracking();
        }

        public async Task<TEntity?> GetByIdAsync(object[] keyValues)
        {
            return await _context.Set<TEntity>()
                .FindAsync(keyValues);
        }

        public async Task<bool> IsExistAsync(Expression<Func<TEntity, bool>> predicate, 
            CancellationToken ct = default)
        {
            return await _context.Set<TEntity>()
                .AnyAsync(predicate, ct);
        }

        public void Add(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
        }

        public void AddRange(IEnumerable<TEntity> entities)
        {
            _context.Set<TEntity>().AddRange(entities);
        }

        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
        }

        public void SaveInclude(TEntity entity, params string[] includedProperties)
        {
            var localEntity = _context.Set<TEntity>().Local.FirstOrDefault(e => e.Id == entity.Id);
            EntityEntry entry;
            if (localEntity == null)
            {
                _context.Set<TEntity>().Attach(entity);
                entry = _context.Entry(entity);
            }
            else
            {
                entry = _context.Entry(localEntity);
                _context.Entry(localEntity).CurrentValues.SetValues(entity);
            }

            foreach (var property in entry.Properties)
            {
                if (property.Metadata.IsPrimaryKey())
                    continue;
                property.IsModified = includedProperties.Contains(property.Metadata.Name);
            }
        }

        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _context.SaveChangesAsync(ct);
        }
    }
}
