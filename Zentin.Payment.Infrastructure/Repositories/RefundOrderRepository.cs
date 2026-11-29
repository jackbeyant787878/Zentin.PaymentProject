using Microsoft.EntityFrameworkCore;
using Zentin.Payment.Domain.Entities.Order;
using Zentin.Payment.Domain.IRepositories;
using Zentin.Payment.Infrastructure.Data;
using static Zentin.Payment.Domain.Enums.Enums;

namespace Zentin.Payment.Infrastructure.Repositories
{
    public sealed class RefundOrderRepository : RepositoryBase<RefundOrder, string>, IRefundOrderRepository
    {
        public RefundOrderRepository(PaymentDbContext dbContext) : base(dbContext) { }

        public async Task<RefundOrder?> GetByMchRefundNoAsync(string mchNo, string mchRefundNo, CancellationToken cancellationToken = default)
        {
            return await DbSet.FirstOrDefaultAsync(r => r.MchNo == mchNo && r.MchRefundNo == mchRefundNo, cancellationToken);
        }

        public async Task<bool> IsExistByMchRefundNoAsync(string mchNo, string mchRefundNo, CancellationToken cancellationToken = default)
        {
            return await DbSet.AsNoTracking().AnyAsync(r => r.MchNo == mchNo && r.MchRefundNo == mchRefundNo, cancellationToken);
        }

        public async Task<bool> HasRefundingOrderAsync(string payOrderId, CancellationToken cancellationToken = default)
        {
            // Same criteria as the UQ_RefundOrder_InFlight filtered index: both Created/Processing count as in-flight (ADR-0007 decision 3)
            return await DbSet.AsNoTracking().AnyAsync(r =>
                r.PayOrderId == payOrderId && (r.State == RefundOrderStatus.Created || r.State == RefundOrderStatus.Processing), cancellationToken);
        }

        public async Task<long> SumSuccessRefundAmountAsync(string payOrderId, CancellationToken cancellationToken = default)
        {
            return await DbSet.AsNoTracking()
                .Where(r => r.PayOrderId == payOrderId && r.State == RefundOrderStatus.Success)
                .SumAsync(r => (long?)r.RefundAmount, cancellationToken) ?? 0;
        }
    }
}
