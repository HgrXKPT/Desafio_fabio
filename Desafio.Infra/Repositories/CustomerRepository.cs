using Desafio.Domain.Entities;
using Desafio.Infra.Base;
using Desafio.Infra.Data;

namespace Desafio.Infra.Repositories;

public class CustomerRepository : BaseRepository<Customer>
{
    public CustomerRepository(AppDbContext context) : base(context) { }
}