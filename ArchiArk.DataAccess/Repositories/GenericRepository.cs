using ArchiArk.Entity.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace ArchiArk.DataAccess.Repositories
{
    public class GenericRepository<TEntity>(AppDbContext _context) : IGenericRepository<TEntity> where TEntity : BaseEntity
    {

        private readonly DbSet<TEntity> _table = _context.Set<TEntity>();

        public async Task CreateAsync(TEntity entity)
        {
            await _context.AddAsync(entity);

        }

        public void Delete(TEntity entity)
        {
            _context.Remove(entity);
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _table.AsNoTracking().ToListAsync();
        }

        public async Task<TEntity> GetByIdAsync(int Id)
        {
            return await _table.FindAsync(Id);
        }

        public IQueryable<TEntity> GetQueryable()
        {
            return _table;
        }

        public void Update(TEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
