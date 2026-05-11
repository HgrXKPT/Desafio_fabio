namespace Desafio.Api.Contracts.Customers.Create;

public sealed record CreateCustomerResponse(
    Guid Id,
    string Name,
    DateTime Birthdate,
    string Email,
    string Cpf
);
