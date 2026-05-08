using Desafio.Domain.Contracts;
using Desafio.Domain.Entities;
using Desafio.SharedKernel.Result;
using MediatR;

namespace Desafio.Application.Customers.Queries.GetAll;

public sealed class GetAllCustomerQueryHandler
    : IRequestHandler<GetAllCustomersQuery, Result<IEnumerable<GetAllCustomerQueryResult>>>
{
    private readonly ICustomerRepository _repository;

    public GetAllCustomerQueryHandler(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<IEnumerable<GetAllCustomerQueryResult>>> Handle(
        GetAllCustomersQuery request,
        CancellationToken cancellationToken)
    {
        var customers = await _repository.GetAllAsync(cancellationToken);

        var result = MapToResult(customers);

        return Result<IEnumerable<GetAllCustomerQueryResult>>.Success(result);
    }

    #region Build Methods

    private IEnumerable<GetAllCustomerQueryResult> MapToResult(IEnumerable<Customer> customers)
    {
        return customers.Select(c => new GetAllCustomerQueryResult(
            c.Id,
            c.Name,
            c.Email,
            c.BirthDate,
            c.Cpf));
    }

    #endregion
}
