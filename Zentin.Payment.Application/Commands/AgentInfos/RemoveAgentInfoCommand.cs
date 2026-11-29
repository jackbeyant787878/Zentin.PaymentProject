using Zentin.Payment.Application.Contracts.Commands;

namespace Zentin.Payment.Application.Commands.AgentInfos
{
    public class RemoveAgentInfoCommand : CommandBase
    {
        /// <summary>
        /// Agent number
        /// </summary>
        public string AgentNo { get; set; }

    }
}
