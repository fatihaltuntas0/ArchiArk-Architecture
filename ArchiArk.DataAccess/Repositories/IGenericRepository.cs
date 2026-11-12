using ArchiArk.Entity.Entities.Common;

namespace ArchiArk.DataAccess.Repositories
{
    public interface IGenericRepository<TEntity> where TEntity: BaseEntity
    {
        Task<List<TEntity>> GetAllAsync();
        IQueryable<TEntity> GetQueryable();
        Task<TEntity?> GetByIdAsync(Guid Id);
        Task CreateAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}
