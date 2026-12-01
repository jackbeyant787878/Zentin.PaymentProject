using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Pay;

namespace Zentin.Payment.Domain.IRepositories
{
    public interface IMchPayPassageRepository : IRepository<MchPayPassage, long>
    {
        Task<bool> IsExistAsync(string appId, string ifCode, string wayCode, CancellationToken cancellationToken = default);
        Task<PagedResult<MchPayPassage>> GetPagedAsync(int pageNumber, int pageSize, string? mchNo, string? appId, string? ifCode, string? wayCode, bool? state, string? sortField, string? sortOrder, CancellationToken cancellationToken = default);
    }
}