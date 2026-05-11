namespace Desafio.Application.Customers.Command.Create;

public sealed record CreateCustomerCommandResult(
    Guid Id,
    string Name,
    DateTime Birthdate,
    string Email,
    string Cpf
);