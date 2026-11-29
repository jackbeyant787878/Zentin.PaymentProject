using Newtonsoft.Json.Linq;

namespace Zentin.Payment.Application.Dto
{
    /// <summary>
    /// Article info
    /// </summary>
    public class SysArticleDto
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
        /// Article subtitle
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// Article type: 1-announcement
        /// </summary>
        public byte ArticleType { get; set; }

        /// <summary>
        /// Article scope ["MCH", "AGENT"]
        /// </summary>
        public JArray ArticleRange { get; set; }

        /// <summary>
        /// Article content
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Publisher
        /// </summary>
        public string Publisher { get; set; }

        /// <summary>
        /// Publish time
        /// </summary>
        public DateTime? PublishTime { get; set; }

        /// <summary>
        /// Creator user ID
        /// </summary>
        public long? CreatedUid { get; set; }

        /// <summary>
        /// Creator name
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Created time
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Updated time
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
