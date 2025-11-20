using congestion.calculator.Core.Domain.Enums;
using System;
namespace congestion.calculator.Core.Domain.Models
{
    public interface IVehicle
    {
        VehicleType Type { get; }
    }
}