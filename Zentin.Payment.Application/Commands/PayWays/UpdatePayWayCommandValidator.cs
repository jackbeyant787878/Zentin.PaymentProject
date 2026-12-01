using FluentValidation;

namespace Zentin.Payment.Application.Commands.PayWays
{
    public sealed class UpdatePayWayCommandValidator : AbstractValidator<UpdatePayWayCommand>
    {
        public UpdatePayWayCommandValidator()
        {
            RuleFor(x => x.WayCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.WayName).NotEmpty().MaximumLength(20);
            RuleFor(x => x.WayType).NotEmpty().MaximumLength(20);
        }
    }
}