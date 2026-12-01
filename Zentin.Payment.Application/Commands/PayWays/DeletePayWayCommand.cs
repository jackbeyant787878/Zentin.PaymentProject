using MediatR;

namespace Zentin.Payment.Application.Commands.PayWays
{
    public sealed record DeletePayWayCommand(string WayCode) : IRequest;
}