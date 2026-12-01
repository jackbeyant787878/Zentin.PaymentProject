using Zentin.Payment.Domain.Abstractions;
using Zentin.Payment.Domain.Entities.Pay;

namespace Zentin.Payment.Domain.IRepositories
{
    public interface IPayWayRepository : IRepository<PayWay, string>
    {
        Task<bool> IsExistWayCodeAsync(string wayCode, CancellationToken cancellationToken = default);
        Task<PagedResult<PayWay>> GetPagedAsync(int pageNumber, int pageSize, string? wayCode, string? wayName, string? wayType, string? sortField, string? sortOrder, CancellationToken cancellationToken = default);
    }
}
