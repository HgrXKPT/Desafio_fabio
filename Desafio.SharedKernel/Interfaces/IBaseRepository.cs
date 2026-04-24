namespace Desafio.SharedKernel.Interfaces;

public interface IBaseRepository<TDomain, TModel> where TModel : class
{
    Task<TDomain> CreateAsync(TDomain entity, CancellationToken cancellationToken);
    Task<TDomain> UpdateAsync(TDomain entity, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<TDomain>> GetAllAsync();


}