using System;
using Zentin.Payment.Domain.Abstractions;

namespace Zentin.Payment.Domain.Events
{
    /// <summary>
    /// Raised when a refund order transitions to failed; consumed by merchant notify (donor RefundOrderController.cs:259).
    /// </summary>
    public sealed record RefundFailedDomainEvent(string RefundOrderId, string PayOrderId, long RefundAmount, string ErrCode, string ErrMsg, DateTime OccurredOnUtc) : IDomainEvent;
}