using Model.Cooperative;
using System.Collections.Generic;
using System.Linq;

namespace Web.Cooperation.Logic
{
    public class GoatDisplayService : IGoatApplicationService
    {
        private readonly IGoatCalculationService goatService;

        public GoatDisplayService(IGoatCalculationService goatCalculationService)
        {
            goatService = goatCalculationService;
        }
        public GoatComputedResult ComputeGoatData(PeopleCoop peopleCoop)
        {
            var goats = peopleCoop.Livestocks
                .Where(livestock => livestock.LivestockType == "Goat" && !livestock.IsSold)
                .ToList();

            decimal foodQuantity = goatService.CalculateFoodQuantity(goats);
            decimal shelterSize = goatService.CalculateShelterSize(goats);

            decimal totalWeight = goats.Sum(goat => goat.Weight);
            decimal meatProduction = goatService.CalculateMeatProduction(totalWeight);
            decimal manureProduction = goatService.CalculateManureProduction(goats.Count);

            int numberOfYears = 1;
            decimal mortalityPercentage = 5;
            decimal averageKidsPerBirth = 2;

            int maleAdultCount = goats.Count(goat => goat.Gender == LivestockGender.Male && goat.Age >= 12);
            int femaleAdultCount = goats.Count(goat => goat.Gender == LivestockGender.Female && goat.Age >= 12);
            int maleKidCount = goats.Count(goat => goat.Gender == LivestockGender.Male && goat.Age < 12);
            int femaleKidCount = goats.Count(goat => goat.Gender == LivestockGender.Female && goat.Age < 12);

            int projectedGoatCount = goatService.CalculateProjectedGoatCount(
                femaleAdultCount,
                maleAdultCount,
                numberOfYears,
                mortalityPercentage,
                averageKidsPerBirth);

            return new GoatComputedResult
            {
                GoatInformation = new List<string>
        {
            $"For {maleAdultCount} adult male goats",
            $"{femaleAdultCount} adult female goats",
            $"{maleKidCount} male kids",
            $"{femaleKidCount} female kids",
            $"you will need to plan {foodQuantity} Kg/day of food",
            $"The shelter size should be {shelterSize} m²",
            $"The expected meat production is {meatProduction:0.##} Kg",
            $"and you can expect a manure production of {manureProduction} Kg per year"
        },
                ProjectedGoatCountInfo =
                    $"Based on the provided data of an initial count of {maleAdultCount + femaleAdultCount} adult goats, " +
                    $"including a mortality rate of {mortalityPercentage}%, and an average of {averageKidsPerBirth} kids per birth, " +
                    $"the projected goat count after {numberOfYears} year is estimated to be {projectedGoatCount} goats"
            };
        }

    }
}
