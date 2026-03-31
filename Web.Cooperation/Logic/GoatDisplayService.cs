
using Business.Cooperative.Api;
using Model.Cooperative;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Web.Cooperation.Logic
{
    public class GoatDisplayService : IGoatApplicationService
    {
        private readonly IBusinessApiCallLogic _apiClient;

        public GoatDisplayService(IBusinessApiCallLogic apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<GoatComputedResult> ComputeGoatData(int coopId)
        {
            var stats = await _apiClient.GetGoatStatisticsAsync(coopId);

            return new GoatComputedResult
            {
                GoatInformation = new List<string>
                {
                    $"For {stats.MaleAdultCount} adult male goats",
                    $"{stats.FemaleAdultCount} adult female goats",
                    $"{stats.MaleKidCount} male kids",
                    $"{stats.FemaleKidCount} female kids",
                    $"you will need to plan {stats.FoodQuantityPerDay:0.##} Kg/day of food",
                    $"The shelter size should be {stats.ShelterSizeInSquareMeters:0.##} m²",
                    $"The expected meat production is {stats.MeatProductionInKg:0.##} Kg",
                    $"and you can expect a manure production of {stats.ManureProductionPerYearInKg:0.##} Kg per year"
                },
                ProjectedGoatCountInfo =
                    $"Based on the provided data of an initial count of {stats.MaleAdultCount + stats.FemaleAdultCount} adult goats, " +
                    $"including a mortality rate of {stats.MortalityPercentage:0.##}%, and an average of {stats.AverageKidsPerBirth:0.##} kids per birth, " +
                    $"the projected goat count after {stats.ProjectionYears} year(s) is estimated to be {stats.ProjectedGoatCount} goats."
            };
        }

       
    }
}
