using FluentValidation;

namespace Zentin.Payment.Application.Commands.TransferOrders
{
    public sealed class CloseTransferOrderCommandValidator : AbstractValidator<CloseTransferOrderCommand>
    {
        public CloseTransferOrderCommandValidator()
        {
            RuleFor(x => x.MchNo).NotEmpty().MaximumLength(64);
            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.TransferId) || !string.IsNullOrWhiteSpace(x.MchOrderNo))
                .WithMessage("mchOrderNo and transferId cannot both be empty");
            RuleFor(x => x.TransferId).MaximumLength(32);
            RuleFor(x => x.MchOrderNo).MaximumLength(64);
        }
    }
}