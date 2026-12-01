using MediatR;
using Zentin.Payment.Application.Dto;

namespace Zentin.Payment.Application.Queries.MchPayPassages
{
    public sealed record GetMchPayPassageQuery(long MchPayPassageId) : IRequest<MchPayPassageDto>;
}