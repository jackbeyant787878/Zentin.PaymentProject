using Microsoft.EntityFrameworkCore;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Pay;
using Zentin.Payment.Domain.IRepositories;
using Zentin.Payment.Infrastructure.Data;

namespace Zentin.Payment.Infrastructure.Repositories
{
    public sealed class PayWayRepository : RepositoryBase<PayWay, string>, IPayWayRepository
    {
        public PayWayRepository(PaymentDbContext dbContext) : base(dbContext) { }

        public async Task<bool> IsExistWayCodeAsync(string wayCode, CancellationToken cancellationToken = default)
        {
            return await DbSet.AsNoTracking().AnyAsync(w => w.WayCode == wayCode.ToUpper(), cancellationToken);
        }

        public async Task<PagedResult<PayWay>> GetPagedAsync(int pageNumber, int pageSize, string? wayCode, string? wayName, string? wayType, string? sortField, string? sortOrder, CancellationToken cancellationToken = default)
        {
            var query = DbSet.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(wayCode))
                query = query.Where(w => w.WayCode == wayCode.ToUpper());
            if (!string.IsNullOrWhiteSpace(wayName))
                query = query.Where(w => w.WayName.Contains(wayName));
            if (!string.IsNullOrWhiteSpace(wayType))
                query = query.Where(w => w.WayType == wayType);

            // Whitelist-based sort; prevents SQL injection via sortField
            query = (sortField?.ToLower(), sortOrder?.ToLower()) switch
            {
                ("waycode", "asc") => query.OrderBy(w => w.WayCode),
                ("waycode", _) => query.OrderByDescending(w => w.WayCode),
                ("wayname", "asc") => query.OrderBy(w => w.WayName),
                ("wayname", _) => query.OrderByDescending(w => w.WayName),
                ("waytype", "asc") => query.OrderBy(w => w.WayType),
                ("waytype", _) => query.OrderByDescending(w => w.WayType),
                _ => query.OrderByDescending(w => w.WayCode).ThenByDescending(w => w.CreatedOnUtc)
            };

            var totalCount = await query.LongCountAsync(cancellationToken);
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PagedResult<PayWay>
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Items = items
            };
        }
    }
}
