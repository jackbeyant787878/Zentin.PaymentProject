
namespace Zentin.Payment.Application.Commands.AgentInfos
{
    public class CreateAgentInfoCommand : AgentInfoCommand
    {
        /// <summary>
        /// Login username
        /// </summary>
        public string LoginUsername { get; set; }

        /// <summary>
        /// Password type
        /// </summary>
        public string PasswordType { get; set; }

        /// <summary>
        /// Login password
        /// </summary>
        public string LoginPassword { get; set; }

        /// <summary>
        /// Whether to send an activation reminder
        /// </summary>
        public byte IsNotify { get; set; }

      
       
    }
}
