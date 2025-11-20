using congestion.calculator.Core.Core.Domain.Enums;

namespace congestion.calculator.Core.Core.Domain.Models
{
    public class Car : IVehicle
    {
        public VehicleType Type => VehicleType.Car;
    }
}