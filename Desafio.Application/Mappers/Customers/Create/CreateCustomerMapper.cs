using Desafio.Application.Customers.Command.Create;
using Desafio.Domain.Entities;

namespace Desafio.Application.Mappers.Customers.Create;

internal static class CreateCustomerMapper
{
    public static Customer ToDomain(CreateCustomerCommand command)
    {
        return Customer.NewCustomer(
            command.Name,
            command.Email,
            command.Birthdate,
            command.Cpf
        );
    }

    public static CreateCustomerCommandResult ToResult(Customer customer)
    {
        return new CreateCustomerCommandResult(
            customer.Id,
            customer.Name,
            customer.BirthDate,
            customer.Email,
            customer.Cpf
        );
    }
}
