using FluentValidation;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed class CreateTransferOrderCommandValidator : AbstractValidator<CreateTransferOrderCommand>
    {
        public CreateTransferOrderCommandValidator()
        {
            RuleFor(x => x.MchNo).NotEmpty().MaximumLength(64);
            RuleFor(x => x.MchName).NotEmpty().MaximumLength(64);
            RuleFor(x => x.AppId).NotEmpty().MaximumLength(64);
            RuleFor(x => x.MchOrderNo).NotEmpty().MaximumLength(64);
            RuleFor(x => x.IfCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.EntryType).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Transfer amount must be greater than 0");
            RuleFor(x => x.AccountNo).NotEmpty().MaximumLength(64);

            // Donor TransferOrderController.cs:73-76: protocol validation only when non-empty
            RuleFor(x => x.NotifyUrl)
                .MaximumLength(128)
                .Must(url => string.IsNullOrWhiteSpace(url) || IsHttpUrl(url))
                .WithMessage("Notify URL must use http:// or https:// protocol");

            RuleFor(x => x.TransferDesc).MaximumLength(128);
            RuleFor(x => x.Currency).MaximumLength(3);
            RuleFor(x => x.AccountName).MaximumLength(64);
            RuleFor(x => x.BankName).MaximumLength(32);
            RuleFor(x => x.ClientIp).MaximumLength(32);
            RuleFor(x => x.ChannelExtra).MaximumLength(512);
            RuleFor(x => x.ExtParam).MaximumLength(128);
        }

        private static bool IsHttpUrl(string url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}