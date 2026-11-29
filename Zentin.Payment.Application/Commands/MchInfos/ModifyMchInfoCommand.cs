
namespace Zentin.Payment.Application.Commands.MchInfos
{
    public class ModifyMchInfoCommand : MchInfoCommand
    {
        /// <summary>
        /// Default password
        /// </summary>
        public bool DefaultPass { get; set; }

        /// <summary>
        /// Reset password
        /// </summary>
        public bool ResetPass { get; set; }

        /// <summary>
        /// Confirm password
        /// </summary>
        public string ConfirmPwd { get; set; }

        /// <summary>
        /// Current system user ID
        /// </summary>
        public long CurrentSysUserId { get; set; }

      
    }
}
