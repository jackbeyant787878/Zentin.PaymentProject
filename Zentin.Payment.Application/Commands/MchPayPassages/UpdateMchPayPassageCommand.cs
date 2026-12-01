using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Commands.MchPayPassages
{
    public sealed record UpdateMchPayPassageCommand : IRequest<MchPayPassageDto>
    {
        public long MchPayPassageId { get; init; }
        public decimal? Rate { get; init; }
        public string? RiskConfig { get; init; }
        public bool? State { get; init; }
    }
}