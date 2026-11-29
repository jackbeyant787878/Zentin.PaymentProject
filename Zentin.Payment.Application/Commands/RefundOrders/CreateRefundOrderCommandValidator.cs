using FluentValidation;

namespace Zentin.Payment.Application.Commands.RefundOrders
{
    public sealed class CreateRefundOrderCommandValidator : AbstractValidator<CreateRefundOrderCommand>
    {
        public CreateRefundOrderCommandValidator()
        {
            RuleFor(x => x.MchNo).NotEmpty().MaximumLength(64);
            RuleFor(x => x.AppId).NotEmpty().MaximumLength(64);
            RuleFor(x => x.MchRefundNo).NotEmpty().MaximumLength(64);
            RuleFor(x => x.RefundAmount).GreaterThan(0);
            RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
            RuleFor(x => x.RefundReason).NotEmpty().MaximumLength(256);
            // Donor RefundOrderController.cs:66-69: either-or validation
            RuleFor(x => x).Must(x => !string.IsNullOrWhiteSpace(x.PayOrderId) || !string.IsNullOrWhiteSpace(x.MchOrderNo))
                .WithMessage("mchOrderNo and payOrderId cannot both be empty");
            // Donor RefundOrderController.cs:118-121: notify URL scheme validation
            RuleFor(x => x.NotifyUrl).MaximumLength(128)
                .Must(url => string.IsNullOrWhiteSpace(url)
                    || (Uri.TryCreate(url, UriKind.Absolute, out var uri)
                        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
                .WithMessage("Notify URL scheme only supports http:// or https://");
        }
    }
}