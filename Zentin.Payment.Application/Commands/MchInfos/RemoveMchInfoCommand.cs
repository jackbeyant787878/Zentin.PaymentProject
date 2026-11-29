
using Zentin.Payment.Application.Contracts.Commands;

namespace Zentin.Payment.Application.Commands.MchInfos
{
    public class RemoveMchInfoCommand : CommandBase
    {
        /// <summary>
        /// Merchant number
        /// </summary>
        public string MchNo { get; set; }


    }
}
