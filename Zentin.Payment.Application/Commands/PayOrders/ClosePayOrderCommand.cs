using FluentValidation;
using MediatR;

namespace Zentin.Payment.Application.Commands.PayOrders
{
    public sealed record ClosePayOrderCommand(string MchNo, string? PayOrderId = null, string? MchOrderNo = null, string? Reason = null) : IRequest;

    public sealed class ClosePayOrderCommandValidator : AbstractValidator<ClosePayOrderCommand>
    {
        public ClosePayOrderCommandValidator()
        {
            RuleFor(x => x.MchNo).NotEmpty().MaximumLength(64);
            // Donor CloseOrderController.cs:53-56: either-or validation
            RuleFor(x => x).Must(x => !string.IsNullOrWhiteSpace(x.PayOrderId) || !string.IsNullOrWhiteSpace(x.MchOrderNo))
                .WithMessage("mchOrderNo and payOrderId cannot both be empty");
            RuleFor(x => x.PayOrderId).MaximumLength(30);
            RuleFor(x => x.Reason).MaximumLength(256);
        }
    }
}