using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Commands.MchPayPassages
{
    public sealed record CreateMchPayPassageCommand : IRequest<MchPayPassageDto>
    {
        public string MchNo { get; init; } = string.Empty;
        public string AppId { get; init; } = string.Empty;
        public string IfCode { get; init; } = string.Empty;
        public string WayCode { get; init; } = string.Empty;
        public decimal Rate { get; init; }
        public string? RiskConfig { get; init; }
        public bool State { get; init; } = true;
    }
}