using Desafio.SharedKernel.Result;
using MediatR;

namespace Desafio.Application.Customers.Command.Create;

public sealed record CreateCustomerCommand(
    string Name,
    DateTime Birthdate,
    string Email,
    string Cpf
) : IRequest<Result<CreateCustomerCommandResult>>;