using Desafio.Domain.Contracts;
using Desafio.Domain.Entities;

namespace Desafio.Infra.Persistence.Repositories;

public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context) { }
}
