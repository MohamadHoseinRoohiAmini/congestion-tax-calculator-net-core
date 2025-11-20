using System;

namespace congestion.calculator.Core.Core.Domain.Entities
{
    public class TollFreeDate
    {
        public int Id { get; set; }
        public int CityConfigId { get; set; }
        public CityConfig City { get; set; } = default!;
        public DateTime Date { get; set; }
    }
}
