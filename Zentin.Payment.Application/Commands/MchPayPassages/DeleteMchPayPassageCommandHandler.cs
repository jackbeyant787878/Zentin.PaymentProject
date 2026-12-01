using MediatR;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.IRepositories;

namespace Zentin.Payment.Application.Commands.MchPayPassages
{
    public sealed class DeleteMchPayPassageCommandHandler(
        IMchPayPassageRepository repository,
        IUnitOfWork unitOfWork) : IRequestHandler<DeleteMchPayPassageCommand>
    {
        public async Task Handle(DeleteMchPayPassageCommand request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.MchPayPassageId, cancellationToken)
                ?? throw new KeyNotFoundException("Payment passage not found");

            repository.Remove(entity);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}