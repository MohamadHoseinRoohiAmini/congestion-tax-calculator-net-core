using congestion.calculator.Core.Core.Domain.Enums;

namespace congestion.calculator.Core.Core.Domain.Entities
{
    public class VehicleTypeConfig
    {
        public int Id { get; set; }
        public int CityConfigId { get; set; }
        public CityConfig City { get; set; } = default!;
        public VehicleType VehicleType { get; set; }
        public bool IsTollFree { get; set; }
    }
}
