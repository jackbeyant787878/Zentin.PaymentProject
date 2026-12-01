namespace Zentin.Payment.Application.Dto
{
    public class MchPayPassageDto
    {
        public long MchPayPassageId { get; set; }
        public string MchNo { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
        public string IfCode { get; set; } = string.Empty;
        public string WayCode { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public string? RiskConfig { get; set; }
        public bool State { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}