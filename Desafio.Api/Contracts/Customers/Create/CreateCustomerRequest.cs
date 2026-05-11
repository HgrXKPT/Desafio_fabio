namespace Desafio.Api.Contracts.Customers.Create;

public sealed record CreateCustomerRequest(
    string Name,
    DateTime Birthdate,
    string Email,
    string Cpf
);
