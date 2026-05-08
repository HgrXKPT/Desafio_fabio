namespace Desafio.Application.Customer.Query.GetAll;

public sealed record GetAllCustomerQueryResult(
    Guid Id,
    string Name,
    string Email,
    DateTime BirthDate,
    string Cpf);
