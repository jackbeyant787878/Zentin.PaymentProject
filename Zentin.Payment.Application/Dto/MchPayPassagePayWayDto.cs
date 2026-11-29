namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Pay way with passage info
    /// </summary>
    public class MchPayPassagePayWayDto : PayWayDto
    {
        /// <summary>
        /// State: 0-disabled, 1-enabled
        /// </summary>
        public byte PassageState { get; set; }

        /// <summary>
        /// State: 0-not configured, 1-configured
        /// </summary>
        public byte IsConfig { get; set; }
    }
}
