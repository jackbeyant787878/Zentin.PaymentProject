using MediatR;
using Microsoft.AspNetCore.Mvc;
using Zentin.Payment.Api.Auth;
using Zentin.Payment.Application.Commands.RefundOrders;
using Zentin.Payment.Application.Queries.RefundOrders;

namespace Zentin.Payment.Api.Controllers
{
    [ApiController]
    [Route("api/refundorders")]
    public sealed class RefundOrderController(IMediator mediator) : ControllerBase
    {
        public sealed record MarkProcessingBody(string ChannelOrderNo);
        public sealed record ConfirmSuccessBody(string? ChannelOrderNo = null);
        public sealed record ConfirmFailBody(string ErrCode, string ErrMsg);

        [HttpPost]
        [Permission("pay:refund:create")]
        public async Task<IActionResult> Create([FromBody] CreateRefundOrderCommand command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.RefundOrderId, mchNo = command.MchNo }, result);
        }

        [HttpGet("{id}")]
        [Permission("pay:refund:query")]
        public async Task<IActionResult> GetById(string id, [FromQuery] string mchNo, CancellationToken cancellationToken)
        {
            var dto = await mediator.Send(new GetRefundOrderQuery(mchNo, RefundOrderId: id), cancellationToken);
            return Ok(dto);
        }

        [HttpGet("by-mchrefundno")]
        [Permission("pay:refund:query")]
        public async Task<IActionResult> GetByMchRefundNo([FromQuery] string mchNo, [FromQuery] string mchRefundNo, CancellationToken cancellationToken)
        {
            var dto = await mediator.Send(new GetRefundOrderQuery(mchNo, MchRefundNo: mchRefundNo), cancellationToken);
            return Ok(dto);
        }

        [HttpPost("{id}/processing")]
        [Permission("pay:refund:processing")]
        public async Task<IActionResult> MarkProcessing(string id, [FromBody] MarkProcessingBody body, CancellationToken cancellationToken)
        {
            await mediator.Send(new MarkRefundProcessingCommand(id, body.ChannelOrderNo), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id}/confirm-success")]
        [Permission("pay:refund:confirm")]
        public async Task<IActionResult> ConfirmSuccess(string id, [FromBody] ConfirmSuccessBody? body, CancellationToken cancellationToken)
        {
            await mediator.Send(new ConfirmRefundSuccessCommand(id, body?.ChannelOrderNo), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id}/confirm-fail")]
        [Permission("pay:refund:confirm")]
        public async Task<IActionResult> ConfirmFail(string id, [FromBody] ConfirmFailBody body, CancellationToken cancellationToken)
        {
            await mediator.Send(new ConfirmRefundFailCommand(id, body.ErrCode, body.ErrMsg), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id}/close")]
        [Permission("pay:refund:close")]
        public async Task<IActionResult> Close(string id, CancellationToken cancellationToken)
        {
            await mediator.Send(new CloseRefundOrderCommand(id), cancellationToken);
            return NoContent();
        }
    }
}