namespace Zentin.Payment.Domain.Abstractions
{
    public abstract class AggregateRoot : BaseEntity, IAggregateRoot
    {

        private readonly List<IDomainEvent> _domainEvents = [];
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
        public void ClearDomainEvents() => _domainEvents.Clear();

    }

    // Domain events are a pure domain concept with no MediatR dependency; the infrastructure layer publishes them wrapped in DomainEventNotification
    public interface IDomainEvent
    {
        DateTime OccurredOnUtc { get; }


    }

}
