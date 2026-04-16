using Desafio.Infra.Model;
using Desafio.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Infra.Base;

public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    private readonly AppDbContext _context;

    public BaseRepository(
        AppDbContext context
    )
    {
        _context = context;
    }

    public async Task<TEntity> CreateAsync(
        TEntity entity,
        CancellationToken cancellationToken
        )
    {

        var entry = await _context.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return entry.Entity;
    }

    public async Task<TEntity> UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken
    )
    {
        var entry = _context.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entry.Entity;
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        var entry = await _context.FindAsync<TEntity>(new object[] { id }, cancellationToken);
        if (entry != null)
        {
            _context.Remove(entry);
            await _context.SaveChangesAsync();
        }

    }
    public async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await _context.Set<TEntity>().AsNoTracking().ToListAsync();
    }
}
