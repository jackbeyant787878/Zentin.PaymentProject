using FluentValidation;

namespace Zentin.Payment.Application.Commands.MchPayPassages
{
    public sealed class CreateMchPayPassageCommandValidator : AbstractValidator<CreateMchPayPassageCommand>
    {
        public CreateMchPayPassageCommandValidator()
        {
            RuleFor(x => x.MchNo).NotEmpty().MaximumLength(64);
            RuleFor(x => x.AppId).NotEmpty().MaximumLength(64);
            RuleFor(x => x.IfCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.WayCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Rate).GreaterThanOrEqualTo(0).WithMessage("Fee rate cannot be negative");
        }
    }
}