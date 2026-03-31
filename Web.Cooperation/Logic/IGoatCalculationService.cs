using Model.Cooperative;
using System.Collections.Generic;

namespace Web.Cooperation.Logic
{
    public interface IGoatCalculationService
    {
        decimal CalculateFoodQuantity(List<Livestock> goats);

        decimal CalculateShelterSize(List<Livestock> goats);

        decimal CalculateMeatProduction(decimal weight);

        decimal CalculateManureProduction(int numberOfGoats);

        int CalculateProjectedGoatCount(
            int initialFemaleCount,
            int initialMaleCount,
            int numberOfYears,
            decimal mortalityPercentage,
            decimal averageKidsPerBirth);
        object BuildStatisticsResponse(List<Livestock> livestocks, int numberOfYears, decimal mortalityPercentage, decimal averageKidsPerBirth);
    }
}