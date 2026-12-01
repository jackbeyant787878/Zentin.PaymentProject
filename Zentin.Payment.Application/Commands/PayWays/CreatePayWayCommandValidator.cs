using FluentValidation;

namespace Zentin.Payment.Application.Commands.PayWays
{
    public sealed class CreatePayWayCommandValidator : AbstractValidator<CreatePayWayCommand>
    {
        public CreatePayWayCommandValidator()
        {
            RuleFor(x => x.WayCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.WayName).NotEmpty().MaximumLength(20);
            RuleFor(x => x.WayType).NotEmpty().MaximumLength(20);
        }
    }
}