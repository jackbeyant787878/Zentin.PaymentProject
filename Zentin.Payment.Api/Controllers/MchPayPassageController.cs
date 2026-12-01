using MediatR;
using Microsoft.AspNetCore.Mvc;
using Zentin.Payment.Api.Auth;
using Zentin.Payment.Application.Commands.MchPayPassages;
using Zentin.Payment.Application.Queries.MchPayPassages;

namespace Zentin.Payment.Api.Controllers
{
    [ApiController]
    [Route("api/mchpaypassages")]
    public sealed class MchPayPassageController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Permission("pay:mchpaypassage:list")]
        public async Task<IActionResult> List([FromQuery] GetMchPayPassagePagedQuery query, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        [Permission("pay:mchpaypassage:view")]
        public async Task<IActionResult> Get(long id, CancellationToken cancellationToken)
        {
            var dto = await mediator.Send(new GetMchPayPassageQuery(id), cancellationToken);
            return Ok(dto);
        }

        [HttpPost]
        [Permission("pay:mchpaypassage:create")]
        public async Task<IActionResult> Create([FromBody] CreateMchPayPassageCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = result.MchPayPassageId }, result);
        }

        [HttpPut("{id:long}")]
        [Permission("pay:mchpaypassage:update")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateMchPayPassageCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command with { MchPayPassageId = id }, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{id:long}")]
        [Permission("pay:mchpaypassage:delete")]
        public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
        {
            await mediator.Send(new DeleteMchPayPassageCommand(id), cancellationToken);
            return NoContent();
        }
    }
}