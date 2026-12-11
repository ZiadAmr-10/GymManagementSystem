using GymManagementSystem.DAL.Data.Context;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.DAL.Repositories.Classes;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity, new() 
{
    protected readonly GymDbContext _dbContext;
    private readonly DbSet<TEntity> _set;

    public Repository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = _dbContext.Set<TEntity>();
    }
    public async Task AddAsync(TEntity entity)
    {
        await _set.AddAsync(entity);
       
    }

    public async Task DeleteAsync(TEntity entity)
    {
        _set.Remove(entity); 
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false)
    {
        return tracking ? await _set.ToListAsync() : await _set.AsNoTracking().ToListAsync(); 
    }

    public async Task<TEntity?> GetByIdAsync(int id)
    {
        return await _set.FindAsync(id);
    }

    public async Task UpdateAsync(TEntity entity)
    {
        _set.Update(entity);
    }
    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression,CancellationToken cancellationToken = default)
    {
        return await _set.AnyAsync(expression, cancellationToken);
    }
    public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default)
        => predicate is null
            ? await _set.AsNoTracking().CountAsync(ct)
            : await _set.AsNoTracking().CountAsync(predicate, ct);
}
