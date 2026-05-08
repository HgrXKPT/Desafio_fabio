namespace Desafio.Application.Customers.Queries.GetAll;

public sealed record GetAllCustomerQueryResult(
    Guid Id,
    string Name,
    string Email,
    DateTime BirthDate,
    string Cpf);
