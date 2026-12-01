using MediatR;
using Microsoft.AspNetCore.Mvc;
using Zentin.Payment.Api.Auth;
using Zentin.Payment.Application.Commands.TransferOrders;
using Zentin.Payment.Application.Queries.TransferOrders;

namespace Zentin.Payment.Api.Controllers
{
    [ApiController]
    [Route("api/transferorders")]
    public sealed class TransferOrderController(IMediator mediator) : ControllerBase
    {
        public sealed record ConfirmSuccessBody(string ChannelOrderNo);
        public sealed record ConfirmFailBody(string ErrCode, string ErrMsg);
        public sealed record CloseBody(string? Reason = null);
        public sealed record CloseByMchOrderNoBody(string MchNo, string MchOrderNo);

        [HttpPost]
        [Permission("pay:transfer:create")]
        public async Task<IActionResult> Create([FromBody] CreateTransferOrderCommand command, CancellationToken cancellationToken)
        {
            // Donor TransferOrderController.cs:181: ClientIp fallback to request IP
            command = command with { ClientIp = command.ClientIp ?? HttpContext.Connection.RemoteIpAddress?.ToString() };
            var result = await mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.TransferId, mchNo = command.MchNo }, result);
        }

        [HttpGet("{id}")]
        [Permission("pay:transfer:query")]
        public async Task<IActionResult> GetById(string id, [FromQuery] string mchNo, CancellationToken cancellationToken)
        {
            var dto = await mediator.Send(new GetTransferOrderQuery(mchNo, TransferId: id), cancellationToken);
            return Ok(dto);
        }

        [HttpGet("by-mchorderno")]
        [Permission("pay:transfer:query")]
        public async Task<IActionResult> GetByMchOrderNo([FromQuery] string mchNo, [FromQuery] string mchOrderNo, CancellationToken cancellationToken)
        {
            var dto = await mediator.Send(new GetTransferOrderQuery(mchNo, MchOrderNo: mchOrderNo), cancellationToken);
            return Ok(dto);
        }

        [HttpPost("{id}/confirm-success")]
        [Permission("pay:transfer:confirm")]
        public async Task<IActionResult> ConfirmSuccess(string id, [FromBody] ConfirmSuccessBody body, CancellationToken cancellationToken)
        {
            await mediator.Send(new ConfirmTransferOrderSuccessCommand(id, body.ChannelOrderNo), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id}/confirm-fail")]
        [Permission("pay:transfer:confirm")]
        public async Task<IActionResult> ConfirmFail(string id, [FromBody] ConfirmFailBody body, CancellationToken cancellationToken)
        {
            await mediator.Send(new ConfirmTransferOrderFailCommand(id, body.ErrCode, body.ErrMsg), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id}/close")]
        [Permission("pay:transfer:close")]
        public async Task<IActionResult> Close(string id, [FromQuery] string mchNo, [FromBody] CloseBody? body, CancellationToken cancellationToken)
        {
            await mediator.Send(new CloseTransferOrderCommand(mchNo, TransferId: id), cancellationToken);
            return NoContent();
        }

        [HttpPost("close-by-mchorderno")]
        [Permission("pay:transfer:close")]
        public async Task<IActionResult> CloseByMchOrderNo([FromBody] CloseByMchOrderNoBody body, CancellationToken cancellationToken)
        {
            await mediator.Send(new CloseTransferOrderCommand(body.MchNo, MchOrderNo: body.MchOrderNo), cancellationToken);
            return NoContent();
        }
    }
}