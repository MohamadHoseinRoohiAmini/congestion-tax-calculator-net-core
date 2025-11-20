using congestion.calculator.Core.Core.Domain.Enums;
using System;
namespace congestion.calculator.Core.Core.Domain.Models
{
    public interface IVehicle
    {
        VehicleType Type { get; }
    }
}