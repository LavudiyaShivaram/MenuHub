using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MenuHub.Application.Common.Interfaces;
using MenuHub.Domain.Common;

namespace MenuHub.Persistence.Repositories;

public sealed class Repository<TEntity> : IRepository<TEntity> where TEntity : Entity
{
    private readonly MenuHubDbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;

    public Repository(MenuHubDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = dbContext.Set<TEntity>();
    }

    public IQueryable<TEntity> Query() => _dbSet.AsQueryable();

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbSet.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        var query = predicate is null ? _dbSet : _dbSet.Where(predicate);
        return await query.ToListAsync(cancellationToken);
    }

    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        _dbSet.AddAsync(entity, cancellationToken).AsTask();

    public void Update(TEntity entity) => _dbSet.Update(entity);

    public void Remove(TEntity entity)
    {
        if (entity is AuditableEntity auditable)
        {
            auditable.IsDeleted = true;
            auditable.DeletedDate = DateTimeOffset.UtcNow;
            _dbSet.Update(entity);
            return;
        }

        _dbSet.Remove(entity);
    }
}
