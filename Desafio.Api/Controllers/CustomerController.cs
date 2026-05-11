using Desafio.Api.Contracts.Customers.Create;
using Desafio.Api.Mappers.Customers.Create;
using Desafio.Application.Customers.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomerController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllCustomersQuery(), ct);

        return result.Match<IActionResult>(
            success => Ok(success),
            failure => BadRequest(failure));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCustomerRequest request,
        CancellationToken ct
    )
    {
        var command = CreateCustomerMapper.ToCommand(request);

        var result = await _mediator.Send(command, ct);

        return result.Match<IActionResult>(
            success => Ok(CreateCustomerMapper.ToResponse(success)),
            failure => BadRequest(failure));
    }
}
