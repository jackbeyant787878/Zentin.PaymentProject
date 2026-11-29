

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// QR code plate template query
    /// </summary>
    public class QrCodeShellQueryDto : PagedQuery
    {
        /// <summary>
        /// Template alias
        /// </summary>
        public string ShellAlias { get; set; }
    }
}
