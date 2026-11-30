using FluentValidation;

namespace Zentin.Payment.Application.Commands.PayOrders
{
    public sealed class CreatePayOrderCommandValidator : AbstractValidator<CreatePayOrderCommand>
    {
        public CreatePayOrderCommandValidator()
        {
            RuleFor(x => x.MchNo).NotEmpty().MaximumLength(64);
            RuleFor(x => x.MchName).NotEmpty().MaximumLength(64);
            RuleFor(x => x.AppId).NotEmpty().MaximumLength(64);
            RuleFor(x => x.MchOrderNo).NotEmpty().MaximumLength(64);
            RuleFor(x => x.WayCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.WayType).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.MchFeeRate).InclusiveBetween(0m, 1m);
            RuleFor(x => x.Subject).NotEmpty().MaximumLength(64);
            RuleFor(x => x.Body).NotEmpty().MaximumLength(256);
            // Donor AbstractPayOrderController.cs:138-145: notify/return URLs are optional; protocol checked only when non-empty
            RuleFor(x => x.NotifyUrl).MaximumLength(128)
                .Must(url => string.IsNullOrWhiteSpace(url) || IsHttpUrl(url))
                .WithMessage("NotifyUrl must be an absolute http/https URL");
            RuleFor(x => x.ReturnUrl).MaximumLength(128)
                .Must(url => string.IsNullOrWhiteSpace(url) || IsHttpUrl(url))
                .WithMessage("ReturnUrl must be an absolute http/https URL");
            RuleFor(x => x.ExpiredTime).GreaterThan(DateTime.UtcNow).When(x => x.ExpiredTime.HasValue);
            RuleFor(x => x.ExpiredSeconds).GreaterThan(0).When(x => x.ExpiredSeconds.HasValue);
            // Donor UnifiedOrderRQ.cs:38-40: currency currently CNY only
            RuleFor(x => x.Currency).Equal("CNY").When(x => !string.IsNullOrWhiteSpace(x.Currency));
            // Donor UnifiedOrderRQ.cs:107: division mode range 0-2
            RuleFor(x => x.DivisionMode).InclusiveBetween(0, 2).When(x => x.DivisionMode.HasValue);
            RuleFor(x => x.SellerRemark).MaximumLength(256);
            RuleFor(x => x.BuyerRemark).MaximumLength(256);
            RuleFor(x => x.QrcId).MaximumLength(64);
        }

        private static bool IsHttpUrl(string url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}