using Desafio.Api.Contracts.Customers.Create;
using Desafio.Application.Customers.Command.Create;

namespace Desafio.Api.Mappers.Customers.Create;

internal static class CreateCustomerMapper
{
    public static CreateCustomerCommand ToCommand(CreateCustomerRequest request)
    {
        return new CreateCustomerCommand(
            request.Name,
            request.Birthdate,
            request.Email,
            request.Cpf
        );
    }

    public static CreateCustomerResponse ToResponse(CreateCustomerCommandResult result)
    {
        return new CreateCustomerResponse(
            result.Id,
            result.Name,
            result.Birthdate,
            result.Email,
            result.Cpf
        );
    }
}
