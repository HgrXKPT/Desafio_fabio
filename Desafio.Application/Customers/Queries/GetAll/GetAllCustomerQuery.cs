using Desafio.SharedKernel.Result;
using MediatR;

namespace Desafio.Application.Customers.Queries.GetAll;

public class GetAllCustomersQuery : IRequest<Result<IEnumerable<GetAllCustomerQueryResult>>> { }
