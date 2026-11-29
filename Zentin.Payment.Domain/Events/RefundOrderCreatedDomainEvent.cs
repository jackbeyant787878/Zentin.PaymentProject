using System;
using Zentin.Payment.Domain.Abstractions;

namespace Zentin.Payment.Domain.Events
{
    /// <summary>
    /// Raised when a refund order is created; consumed by channel refund submission (S5).
    /// </summary>
    public sealed record RefundOrderCreatedDomainEvent(string RefundOrderId, string PayOrderId, long RefundAmount, DateTime OccurredOnUtc) : IDomainEvent;
}