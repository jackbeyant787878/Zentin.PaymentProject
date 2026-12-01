using MediatR;
using Microsoft.AspNetCore.Mvc;
using Zentin.Payment.Api.Auth;
using Zentin.Payment.Application.Commands.PayWays;
using Zentin.Payment.Application.Queries.PayWays;

namespace Zentin.Payment.Api.Controllers
{
    [ApiController]
    [Route("api/payways")]
    public sealed class PayWayController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Permission("pay:payway:list")]
        public async Task<IActionResult> List([FromQuery] GetPayWayPagedQuery query, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{wayCode}")]
        [Permission("pay:payway:view")]
        public async Task<IActionResult> Get(string wayCode, CancellationToken cancellationToken)
        {
            var dto = await mediator.Send(new GetPayWayQuery(wayCode), cancellationToken);
            return Ok(dto);
        }

        [HttpPost]
        [Permission("pay:payway:create")]
        public async Task<IActionResult> Create([FromBody] CreatePayWayCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(Get), new { wayCode = result.WayCode }, result);
        }

        [HttpPut("{wayCode}")]
        [Permission("pay:payway:update")]
        public async Task<IActionResult> Update(string wayCode, [FromBody] UpdatePayWayCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command with { WayCode = wayCode }, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{wayCode}")]
        [Permission("pay:payway:delete")]
        public async Task<IActionResult> Delete(string wayCode, CancellationToken cancellationToken)
        {
            await mediator.Send(new DeletePayWayCommand(wayCode), cancellationToken);
            return NoContent();
        }
    }
}