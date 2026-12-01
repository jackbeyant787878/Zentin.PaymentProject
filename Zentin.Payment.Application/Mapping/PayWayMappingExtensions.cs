using Zentin.Payment.Application.Dto;
using Zentin.Payment.Domain.Entities.Pay;

namespace Zentin.Payment.Application.Mapping
{
    public static class PayWayMappingExtensions
    {
        public static PayWayDto ToDto(this PayWay entity) => new()
        {
            WayCode = entity.WayCode,
            WayName = entity.WayName,
            WayType = entity.WayType,
            State = entity.State,
            CreatedAt = entity.CreatedOnUtc,
            UpdatedAt = entity.UpdatedOnUtc
        };
    }
}