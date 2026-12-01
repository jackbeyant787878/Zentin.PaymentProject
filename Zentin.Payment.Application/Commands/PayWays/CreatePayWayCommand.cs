using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Commands.PayWays
{
    public sealed record CreatePayWayCommand : IRequest<PayWayDto>
    {
        public string WayCode { get; init; } = string.Empty;
        public string WayName { get; init; } = string.Empty;
        public string WayType { get; init; } = string.Empty;
        public bool State { get; init; } = true;
    }
}