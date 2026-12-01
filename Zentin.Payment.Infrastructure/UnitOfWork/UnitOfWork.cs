using DotNetCore.CAP;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using Zentin.Payment.Application.Contracts.IntegrationEvents;
using Zentin.Payment.Application.Contracts.Notifications;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Events;
using Zentin.Payment.Infrastructure.Data;

namespace Zentin.Payment.Infrastructure.UnitOfWork
{
    /// <summary>
    /// unit of work implementation, unifying transactions, commits, and domain event publishing
    /// </summary>
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IPublisher _publisher;
        private readonly ICapPublisher _capPublisher;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(PaymentDbContext dbContext, IPublisher publisher, ICapPublisher capPublisher)
        {
            _dbContext = dbContext;
            _publisher = publisher;
            _capPublisher = capPublisher;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var domainEvents = CollectDomainEvents();
            if (domainEvents.Count == 0)
                return await _dbContext.SaveChangesAsync(cancellationToken);

            var result = 0;
            // EnableRetryOnFailure's execution strategy disallows bare user transactions; wrap everything in the strategy to support transient-fault retries
            var strategy = _dbContext.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                // Outbox and business writes share one transaction: both commit or both roll back (ADR-0006)
                await using var transaction = _dbContext.Database.BeginTransaction(_capPublisher, autoCommit: false);
                result = await _dbContext.SaveChangesAsync(cancellationToken);

                foreach (var @event in domainEvents)
                {
                    var message = MapToIntegrationEvent(@event);
                    if (message == null) continue;

                    if (message.Value.Delay != null)
                        await _capPublisher.PublishDelayAsync(message.Value.Delay.Value, message.Value.Topic, message.Value.Payload, headers: new Dictionary<string, string>(), cancellationToken: cancellationToken);
                    else
                        await _capPublisher.PublishAsync(message.Value.Topic, message.Value.Payload, cancellationToken: cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
            });

            // In-process subscribers are dispatched after commit so they see committed state
            foreach (var @event in domainEvents)
                await _publisher.Publish(new DomainEventNotification(@event), cancellationToken);

            return result;
        }

        public async Task<IDbTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            _transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            return _transaction.GetDbTransaction();
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null) return;
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null) return;
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        private List<IDomainEvent> CollectDomainEvents()
        {
            var entries = _dbContext.ChangeTracker.Entries<AggregateRoot>()
                .Where(e => e.Entity.DomainEvents.Any()).ToList();

            var events = entries.SelectMany(e => e.Entity.DomainEvents).ToList();
            entries.ForEach(e => e.Entity.ClearDomainEvents());
            return events;
        }

        // Explicit mapping table; reflection scanning is forbidden (spirit of iron rule 5); register new domain events here when they need outbound publishing
        private static (string Topic, object Payload, TimeSpan? Delay)? MapToIntegrationEvent(IDomainEvent @event) => @event switch
        {
            PayOrderPaidDomainEvent paid => (IntegrationEventTopics.PayOrderPaid,
                new PayOrderPaidIntegrationEvent(paid.PayOrderId, paid.MchNo, paid.Amount, paid.OccurredOnUtc), null),
            MchNotifyCreatedDomainEvent created => (IntegrationEventTopics.MchNotifyDispatch,
                new MchNotifyDispatchIntegrationEvent(created.NotifyId), null),
            MchNotifyAttemptedDomainEvent attempted => (IntegrationEventTopics.MchNotifyDispatch,
                new MchNotifyDispatchIntegrationEvent(attempted.NotifyId), TimeSpan.FromSeconds(attempted.DelaySeconds)),
            RefundOrderCreatedDomainEvent refundCreated => (IntegrationEventTopics.RefundOrderCreated,
                new RefundOrderCreatedIntegrationEvent(refundCreated.RefundOrderId, refundCreated.PayOrderId, refundCreated.RefundAmount, refundCreated.OccurredOnUtc), null),
            RefundSuccessDomainEvent refundSuccess => (IntegrationEventTopics.RefundOrderSuccess,
                new RefundOrderSuccessIntegrationEvent(refundSuccess.RefundOrderId, refundSuccess.PayOrderId, refundSuccess.RefundAmount, refundSuccess.OccurredOnUtc), null),
            RefundFailedDomainEvent refundFailed => (IntegrationEventTopics.RefundOrderFailed,
                new RefundOrderFailedIntegrationEvent(refundFailed.RefundOrderId, refundFailed.PayOrderId, refundFailed.RefundAmount, refundFailed.ErrCode, refundFailed.ErrMsg, refundFailed.OccurredOnUtc), null),
            TransferSuccessDomainEvent transferSuccess => (IntegrationEventTopics.TransferOrderSuccess,
                new TransferOrderSuccessIntegrationEvent(transferSuccess.transferId, transferSuccess.mchNo, transferSuccess.amount, transferSuccess.OccurredOnUtc), null),
            _ => null
        };

        public void Dispose()
        {
            _transaction?.Dispose();
            // DbContext lifetime is managed by the DI container (object pool); do not dispose it manually here
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null) await _transaction.DisposeAsync();
            // DbContext lifetime is managed by the DI container (object pool); do not dispose it manually here
        }

        public async Task<bool> CommitAsync()
        {
            return await _dbContext.SaveChangesAsync() > 0;
        }
    }
}