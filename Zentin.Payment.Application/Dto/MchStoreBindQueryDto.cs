namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// User-bound merchant store query
    /// </summary>
    public class MchStoreBindQueryDto : MchStoreQueryDto
    {
        /// <summary>
        /// User ID
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// User type: 1-super admin, 2-normal operator, 3-merchant extender, 11-store manager, 12-store clerk
        /// </summary>
        public byte UserType { get; set; }
    }
}
