using Model.Cooperative;
using System.Collections.Generic;

namespace Business.Cooperative
{
    public interface IGoatCalculationService
    {
        GoatStatisticsDto BuildStatisticsResponse(
            IEnumerable<Livestock> livestocks,
            int numberOfYears = 1,
            decimal mortalityPercentage = 5m,
            decimal averageKidsPerBirth = 2m);
    }
}