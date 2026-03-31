using Model.Cooperative;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Business.Cooperative
{
    public class GoatCalculationService : IGoatCalculationService
    {
        private const string GoatType = "Goat";

        private const decimal SpacePerKid = 1.20m;
        private const decimal SpacePerAdultFemale = 0.80m;
        private const decimal SpacePerAdultMale = 2.00m;

        private const decimal FoodQuantityKid = 0.30m;
        private const decimal FoodQuantityYoung = 0.10m;
        private const decimal FoodQuantityAdult = 0.30m;

        private const decimal MeatProductionFactor = 0.48m;
        private const decimal ManureProductionPerThreeGoats = 2000m;

        public GoatStatisticsDto BuildStatisticsResponse(
            IEnumerable<Livestock> livestocks,
            int numberOfYears = 1,
            decimal mortalityPercentage = 5m,
            decimal averageKidsPerBirth = 2m)
        {
            if (livestocks == null)
                throw new ArgumentNullException(nameof(livestocks));

            if (numberOfYears < 0)
                throw new ArgumentOutOfRangeException(nameof(numberOfYears));

            if (mortalityPercentage < 0 || mortalityPercentage > 100)
                throw new ArgumentOutOfRangeException(nameof(mortalityPercentage));

            if (averageKidsPerBirth < 0)
                throw new ArgumentOutOfRangeException(nameof(averageKidsPerBirth));

            var goats = livestocks
                .Where(x => x.LivestockType == GoatType && !x.IsSold)
                .ToList();

            int maleAdultCount = goats.Count(x => x.Gender == LivestockGender.Male && x.Age >= 12);
            int femaleAdultCount = goats.Count(x => x.Gender == LivestockGender.Female && x.Age >= 12);
            int maleKidCount = goats.Count(x => x.Gender == LivestockGender.Male && x.Age < 12);
            int femaleKidCount = goats.Count(x => x.Gender == LivestockGender.Female && x.Age < 12);

            decimal totalWeight = goats.Sum(x => x.Weight);

            return new GoatStatisticsDto
            {
                TotalGoatCount = goats.Count,
                MaleAdultCount = maleAdultCount,
                FemaleAdultCount = femaleAdultCount,
                MaleKidCount = maleKidCount,
                FemaleKidCount = femaleKidCount,
                FoodQuantityPerDay = CalculateFoodQuantity(goats),
                ShelterSizeInSquareMeters = CalculateShelterSize(goats),
                MeatProductionInKg = CalculateMeatProduction(totalWeight),
                ManureProductionPerYearInKg = CalculateManureProduction(goats.Count),
                ProjectionYears = numberOfYears,
                MortalityPercentage = mortalityPercentage,
                AverageKidsPerBirth = averageKidsPerBirth,
                ProjectedGoatCount = CalculateProjectedGoatCount(
                    femaleAdultCount,
                    maleAdultCount,
                    numberOfYears,
                    mortalityPercentage,
                    averageKidsPerBirth)
            };
        }

        private decimal CalculateFoodQuantity(List<Livestock> goats)
        {
            decimal totalFoodQuantity = 0m;

            foreach (var goat in goats)
            {
                if (goat.Age < 12)
                    totalFoodQuantity += FoodQuantityKid;
                else if (goat.Age < 36)
                    totalFoodQuantity += FoodQuantityYoung;
                else
                    totalFoodQuantity += FoodQuantityAdult;
            }

            return totalFoodQuantity;
        }

        private decimal CalculateShelterSize(List<Livestock> goats)
        {
            decimal totalSpaceRequired = 0m;

            foreach (var goat in goats)
            {
                if (goat.Age < 12)
                    totalSpaceRequired += SpacePerKid;
                else if (goat.Gender == LivestockGender.Male)
                    totalSpaceRequired += SpacePerAdultMale;
                else
                    totalSpaceRequired += SpacePerAdultFemale;
            }

            return totalSpaceRequired;
        }

        private decimal CalculateMeatProduction(decimal totalWeight)
        {
            return totalWeight * MeatProductionFactor;
        }

        private decimal CalculateManureProduction(int numberOfGoats)
        {
            return (numberOfGoats / 3m) * ManureProductionPerThreeGoats;
        }

        private int CalculateProjectedGoatCount(
            int initialFemaleCount,
            int initialMaleCount,
            int numberOfYears,
            decimal mortalityPercentage,
            decimal averageKidsPerBirth)
        {
            decimal survivalRate = 1 - (mortalityPercentage / 100m);

            decimal femaleCount = initialFemaleCount;
            decimal maleCount = initialMaleCount;

            for (int year = 0; year < numberOfYears; year++)
            {
                decimal survivingKids = femaleCount * averageKidsPerBirth * survivalRate;

                decimal femaleKids = survivingKids / 2m;
                decimal maleKids = survivingKids / 2m;

                femaleCount += femaleKids;
                maleCount += maleKids;
            }

            return (int)Math.Round(femaleCount + maleCount, MidpointRounding.AwayFromZero);
        }
    }
}