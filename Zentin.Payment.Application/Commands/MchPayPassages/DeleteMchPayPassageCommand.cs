using MediatR;

namespace Zentin.Payment.Application.Commands.MchPayPassages
{
    public sealed record DeleteMchPayPassageCommand(long MchPayPassageId) : IRequest;
}