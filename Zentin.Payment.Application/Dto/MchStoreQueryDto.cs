using Zentin.Payment.Application.Contracts.Queries.Abstractions;
using Zentin.Payment.Domain.Entities.Merchant;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant store query
    /// </summary>
    public class MchStoreQueryDto : PagedQuery
    {
        /// <summary>
        /// Store ID
        /// </summary>
        public long? StoreId { get; set; }

        /// <summary>
        /// Store name
        /// </summary>
        public string StoreName { get; set; }

        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }
    }

    public class MchStoreQueryResult
    {
        public MchStore MchStore { get; set; }
        public MchInfo MchInfo { get; set; }
    }
}
