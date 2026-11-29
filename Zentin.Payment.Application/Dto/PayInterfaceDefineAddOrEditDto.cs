namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay interface definition add/edit DTO
    /// </summary>
    public class PayInterfaceDefineAddOrEditDto : PayInterfaceDefineDto
    {
        /// <summary>
        /// Supported pay ways
        /// </summary>
        public string WayCodeStrs { get; set; }
    }
}
