using Desafio.Domain.Entities;

namespace Desafio.Infra.Persistence.Repositories;

public class CustomerRepository : BaseRepository<Customer>
{
    public CustomerRepository(AppDbContext context) : base(context) { }
}
