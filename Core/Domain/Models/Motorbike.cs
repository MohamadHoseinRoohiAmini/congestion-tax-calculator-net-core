using congestion.calculator.Core.Domain.Enums;

namespace congestion.calculator.Core.Domain.Models
{
    public class Motorbike : IVehicle
    {
        public VehicleType Type => VehicleType.Motorcycle;
    }
}