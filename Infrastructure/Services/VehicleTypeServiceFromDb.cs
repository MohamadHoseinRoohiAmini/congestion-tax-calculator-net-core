using congestion.calculator.Core.Core.Domain.Models;
using congestion.calculator.Core.Core.Domain.Services;
using congestion.calculator.Infrastructure.Presistence;
using System.Linq;

namespace congestion.calculator.Infrastructure.Services
{
    public class VehicleTypeServiceFromDb : IVehicleTypeService
    {
        private readonly TaxDbContext _context;

        public VehicleTypeServiceFromDb(TaxDbContext context)
        {
            _context = context;
        }

        public bool IsTollFree(IVehicle vehicle, int cityId)
        {
            if (vehicle == null)
                return false;

            var config = _context.VehicleTypeConfigs
                .FirstOrDefault(v => v.CityConfigId == cityId && v.VehicleType == vehicle.Type);

            return config?.IsTollFree ?? false;
        }
    }
}
