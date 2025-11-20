using congestion.calculator.Core.Core.Domain.Enums;

namespace congestion.calculator.Core.Core.Domain.Models
{
    public class Motorbike : IVehicle
    {
        public VehicleType Type => VehicleType.Motorcycle;
    }
}