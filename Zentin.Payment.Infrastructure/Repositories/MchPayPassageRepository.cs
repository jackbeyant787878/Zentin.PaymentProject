using Microsoft.EntityFrameworkCore;
using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Pay;
using Zentin.Payment.Domain.IRepositories;
using Zentin.Payment.Infrastructure.Data;

namespace Zentin.Payment.Infrastructure.Repositories
{
    public sealed class MchPayPassageRepository : RepositoryBase<MchPayPassage, long>, IMchPayPassageRepository
    {
        public MchPayPassageRepository(PaymentDbContext dbContext) : base(dbContext) { }

        public async Task<bool> IsExistAsync(string appId, string ifCode, string wayCode, CancellationToken cancellationToken = default)
        {
            return await DbSet.AsNoTracking().AnyAsync(p => p.AppId == appId && p.IfCode == ifCode && p.WayCode == wayCode, cancellationToken);
        }

        public async Task<PagedResult<MchPayPassage>> GetPagedAsync(int pageNumber, int pageSize, string? mchNo, string? appId, string? ifCode, string? wayCode, bool? state, string? sortField, string? sortOrder, CancellationToken cancellationToken = default)
        {
            var query = DbSet.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(mchNo))
                query = query.Where(p => p.MchNo == mchNo);
            if (!string.IsNullOrWhiteSpace(appId))
                query = query.Where(p => p.AppId == appId);
            if (!string.IsNullOrWhiteSpace(ifCode))
                query = query.Where(p => p.IfCode == ifCode);
            if (!string.IsNullOrWhiteSpace(wayCode))
                query = query.Where(p => p.WayCode == wayCode);
            if (state.HasValue)
                query = query.Where(p => p.State == state.Value);

            query = (sortField?.ToLower(), sortOrder?.ToLower()) switch
            {
                ("mchno", "asc") => query.OrderBy(p => p.MchNo),
                ("mchno", _) => query.OrderByDescending(p => p.MchNo),
                ("appid", "asc") => query.OrderBy(p => p.AppId),
                ("appid", _) => query.OrderByDescending(p => p.AppId),
                ("ifcode", "asc") => query.OrderBy(p => p.IfCode),
                ("ifcode", _) => query.OrderByDescending(p => p.IfCode),
                ("waycode", "asc") => query.OrderBy(p => p.WayCode),
                ("waycode", _) => query.OrderByDescending(p => p.WayCode),
                _ => query.OrderByDescending(p => p.MchPayPassageId)
            };

            var totalCount = await query.LongCountAsync(cancellationToken);
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PagedResult<MchPayPassage> { TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize, Items = items };
        }
    }
}