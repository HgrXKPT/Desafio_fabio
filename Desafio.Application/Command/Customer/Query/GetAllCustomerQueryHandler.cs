using Desafio.Infra.Repositories;
using MediatR;

namespace Desafio.Application.Customer.Query.GetAll;

public sealed class GetAllCustomerQueryHandler
    : IRequestHandler<GetAllCustomersQuery, IEnumerable<Domain.Entities.Customer>>
{
    private readonly CustomerRepository _repository;

    public GetAllCustomerQueryHandler(CustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Domain.Entities.Customer>> Handle(
        GetAllCustomersQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync(cancellationToken);
    }
}