using System.Runtime.CompilerServices;
using Desafio.Infra.Base;
using Desafio.Infra.Model;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Infra.Repositories;

public class CustomerRepository
: BaseRepository<Desafio.Domain.Entities.Customer, Customer>
{
    public CustomerRepository(AppDbContext context) : base(context)
    {

    }

    public async Task<Domain.Entities.Customer> FindByEmail(
        string email,
        CancellationToken cancellationToken
        )
    {
        var model = await _context.Customers.FirstOrDefaultAsync(m => m.Email == email);
        if (model == null)
            throw new KeyNotFoundException(nameof(email));

        return ToDomain(model);
    }

    public async Task<Domain.Entities.Customer> FindByCpf(
       string cpf,
       CancellationToken cancellationToken
       )
    {
        var model = await _context.Customers.FirstOrDefaultAsync(m => m.Cpf == cpf);
        if (model == null)
            throw new KeyNotFoundException(nameof(cpf));

        return ToDomain(model);
    }


    protected override Customer ToModel(Domain.Entities.Customer d)
    {
        var model = Customer.NewCustomer(d.Name, d.Email, d.BirthDate, d.Cpf);
        model.Id = d.Id;
        return model;

    }

    protected override Domain.Entities.Customer ToDomain(Infra.Model.Customer m)
    {
        var domain = Domain.Entities.Customer.NewCustomer(m.Name, m.Email, m.BirthDate, m.Cpf);
        domain.Id = m.Id;
        return domain;
    }

}