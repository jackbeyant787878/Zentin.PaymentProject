

using Zentin.Payment.Application.Contracts.Queries.Abstractions;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Article query
    /// </summary>
    public class SysArticleQueryDto : DatePagedQuery
    {
        /// <summary>
        /// Article ID
        /// </summary>
        public long? ArticleId { get; set; }

        /// <summary>
        /// Article title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Article type: 1-announcement
        /// </summary>
        public byte? ArticleType { get; set; }

        /// <summary>
        /// Article scope
        /// </summary>
        public string ArticleRange { get; set; }
    }
}
