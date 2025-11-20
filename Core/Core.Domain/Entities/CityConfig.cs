namespace congestion.calculator.Core.Core.Domain.Entities
{
    public class CityConfig
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public bool IsWeekendTollFree { get; set; } = true;
        public bool IsJulyTollFree { get; set; } = true;
        public int DailyCap { get; set; } = 60;
        public int Year { get; set; } = 2013;
    }
}
