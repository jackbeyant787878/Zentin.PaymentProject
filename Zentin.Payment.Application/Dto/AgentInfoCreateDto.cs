namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Agent info create DTO
    /// </summary>
    public class AgentInfoCreateDto : AgentInfoDto
    {
        /// <summary>
        /// Initial user ID (the user allowed to log in as the agent when the agent is created)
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
        /// Whether to send an activation notification
        /// </summary>
        public byte IsNotify { get; set; }
    }
}
