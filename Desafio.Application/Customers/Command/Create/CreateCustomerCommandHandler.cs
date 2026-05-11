using Desafio.Application.Mappers.Customers.Create;
using Desafio.Domain.Contracts;
using Desafio.SharedKernel.Result;
using MediatR;

namespace Desafio.Application.Customers.Command.Create;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Result<CreateCustomerCommandResult>>
{
    private readonly ICustomerRepository _repository;

    public CreateCustomerCommandHandler(
        ICustomerRepository repository
    )
    {
        _repository = repository;
    }

    public async Task<Result<CreateCustomerCommandResult>> Handle(
        CreateCustomerCommand command,
        CancellationToken cancellationToken
    )
    {
        var domainCustomer = CreateCustomerMapper.ToDomain(command);
        await _repository.CreateAsync(domainCustomer, cancellationToken);

        return CreateCustomerMapper.ToResult(domainCustomer);
    }
}
