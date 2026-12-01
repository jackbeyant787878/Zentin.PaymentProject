using Zentin.Payment.Application.Dto;
using Zentin.Payment.Domain.Entities.Pay;

namespace Zentin.Payment.Application.Mapping
{
    public static class MchPayPassageMappingExtensions
    {
        public static MchPayPassageDto ToDto(this MchPayPassage entity) => new()
        {
            MchPayPassageId = entity.MchPayPassageId,
            MchNo = entity.MchNo,
            AppId = entity.AppId,
            IfCode = entity.IfCode,
            WayCode = entity.WayCode,
            Rate = entity.Rate,
            RiskConfig = entity.RiskConfig,
            State = entity.State,
            CreatedAt = entity.CreatedOnUtc,
            UpdatedAt = entity.UpdatedOnUtc
        };
    }
}