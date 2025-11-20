using System;

namespace congestion.calculator.Core.Core.Domain.Entities
{
    public class TollInterval
    {
        public int Id { get; set; }
        public int CityConfigId { get; set; }
        public CityConfig City { get; set; } = default!;
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public int Amount { get; set; }
    }
}
