using congestion.calculator.Core.Domain.Enums;

namespace congestion.calculator.Core.Domain.Models
{
    public class Car : IVehicle
    {
        public VehicleType Type => VehicleType.Car;
    }
}