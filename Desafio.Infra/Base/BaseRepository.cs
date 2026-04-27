using Desafio.Infra.Model;
using Desafio.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Infra.Base;

public abstract class BaseRepository<TDomain, TModel> : IBaseRepository<TDomain, TModel>
where TDomain : class
where TModel : class
{
    protected readonly AppDbContext _context;

    public BaseRepository(
        AppDbContext context
    )
    {
        _context = context;
    }

    public async Task<TDomain> CreateAsync(
        TDomain entity,
        CancellationToken cancellationToken
        )
    {
        //Anotacao de aprendizado
        //Domain = "Dados de entrada de saida".
        //Model = "Existencia apenas dentro do contexto do repositorio/banco"
        var model = ToModel(entity);
        var result = await _context.AddAsync(model, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return ToDomain(result.Entity);
    }

    public async Task<TDomain> UpdateAsync(
        TDomain entity,
        CancellationToken cancellationToken
    )
    {
        var model = ToModel(entity);
        var result = _context.Update(model);
        await _context.SaveChangesAsync(cancellationToken);
        return ToDomain(result.Entity); ;
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken
    )
    {

        var result = await _context.FindAsync<TModel>(new object[] { id }, cancellationToken);
        if (result != null)
        {
            _context.Remove(result);
            await _context.SaveChangesAsync();
        }

    }
    public async Task<IEnumerable<TDomain>> GetAllAsync()
    {
        var models = await _context.Set<TModel>().AsNoTracking().ToListAsync();
        return models.Select(m => ToDomain(m));
    }

    protected abstract TModel ToModel(TDomain domain);
    protected abstract TDomain ToDomain(TModel model);

}
