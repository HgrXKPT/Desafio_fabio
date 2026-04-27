using MediatR;

namespace Desafio.Application.Customer.Query.GetAll;

public class GetAllCustomersQuery : IRequest<IEnumerable<Domain.Entities.Customer>> { }