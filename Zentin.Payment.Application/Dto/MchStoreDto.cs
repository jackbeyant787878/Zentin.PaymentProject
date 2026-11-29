
using Zentin.Payment.Application.Contracts;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Merchant store
    /// </summary>
    public class MchStoreDto : ExtensibleDto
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

        /// <summary>
        /// ISV number
        /// </summary>
        public string IsvNo { get; set; }

        /// <summary>
        /// Contact phone
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// Store logo
        /// </summary>
        public string StoreLogo { get; set; }

        /// <summary>
        /// Storefront photo
        /// </summary>
        public string StoreOuterImg { get; set; }

        /// <summary>
        /// Store interior photo
        /// </summary>
        public string StoreInnerImg { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// Province code
        /// </summary>
        public string ProvinceCode { get; set; }

        /// <summary>
        /// City code
        /// </summary>
        public string CityCode { get; set; }

        /// <summary>
        /// District code
        /// </summary>
        public string DistrictCode { get; set; }

        /// <summary>
        /// Detailed address
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Longitude
        /// </summary>
        public string Lng { get; set; }

        /// <summary>
        /// Latitude
        /// </summary>
        public string Lat { get; set; }

        /// <summary>
        /// Whether default: 0-no, 1-yes
        /// </summary>
        public byte? DefaultFlag { get; set; }

        /// <summary>
        /// Bound AppId
        /// </summary>
        public string BindAppId { get; set; }

        /// <summary>
        /// Creator user ID
        /// </summary>
        public long? CreatedUid { get; set; }

        /// <summary>
        /// Creator name
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
