using MediatR;
using Zentin.Payment.Domain.Abstractions;

namespace Zentin.Payment.Application.Contracts.Notifications
{
    // Domain events (IDomainEvent) themselves have no MediatR dependency; this adapter lets the infrastructure layer publish via MediatR and the application layer subscribe via MediatR
    public sealed class DomainEventNotification : INotification
    {
        public IDomainEvent DomainEvent { get; }

        public DomainEventNotification(IDomainEvent domainEvent) => DomainEvent = domainEvent;
    }
}
