namespace Business.Cooperative
{
    public class GoatStatisticsDto
    {
        public int TotalGoatCount { get; set; }

        public int MaleAdultCount { get; set; }
        public int FemaleAdultCount { get; set; }
        public int MaleKidCount { get; set; }
        public int FemaleKidCount { get; set; }

        public decimal FoodQuantityPerDay { get; set; }
        public decimal ShelterSizeInSquareMeters { get; set; }
        public decimal MeatProductionInKg { get; set; }
        public decimal ManureProductionPerYearInKg { get; set; }

        public int ProjectionYears { get; set; }
        public decimal MortalityPercentage { get; set; }
        public decimal AverageKidsPerBirth { get; set; }
        public int ProjectedGoatCount { get; set; }
    }
}
