using Desafio.SharedKernel.Result;
using MediatR;

namespace Desafio.Application.Customer.Query.GetAll;

public class GetAllCustomersQuery : IRequest<Result<IEnumerable<GetAllCustomerQueryResult>>> { }
