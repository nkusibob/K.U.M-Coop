using System.Collections.Generic;
using Model.Cooperative;

namespace Web.Cooperation.Models.ViewModel
{
    public class CoopDetailsViewModel : PeopleCoop
    {
        public int CoopId { get; set; }

        public string CoopTitle { get; set; }

        public string CoopPitch { get; set; }

        public int? ManagerId { get; set; }

        public ProjectionSummary Projection { get; set; }

        public ExpenseBreakdown Expenses { get; set; }

        public GoatInsights GoatInsights { get; set; }

        public List<LivestockImage> Images { get; set; } = new();

        public List<PersonPicture> PersonImages { get; set; } = new();
    }

    public record ProjectionSummary
    {
        public string SimulationPeriod { get; init; }

        public List<ProjectBoard> ProjectionResult { get; init; }

        public string AccountSummary { get; init; }

        public decimal TotalManagerSalary { get; init; }

        public decimal TotalEmployeeSalary { get; init; }

        public decimal GrandTotal { get; init; }

        public decimal TotalInvestment { get; init; }

        public decimal TotalExpenses { get; init; }

        public decimal TotalFees { get; init; }

        public decimal CurrentBalance { get; init; }

        public int NumberOfProjects { get; init; }

        public int NumberOfEmployees { get; init; }

        public string TotalEmployeeSalariesFormatted { get; init; }

        public string ManagerSalaryFormatted { get; init; }

        public string TotalProjectExpensesFormatted { get; init; }

        public string NetBenefitFormatted { get; init; }
    }

    public record ExpenseBreakdown
    {
        public Dictionary<string, decimal> ExpenseByCategory { get; init; }

        public List<ExpenseByCategoryAndDateModel> ExpenseByCategoryAndDate { get; init; }

        public Dictionary<string, decimal> SoldLivestock { get; init; }

        public Dictionary<string, decimal> NetProfitByMonth { get; init; }
    }

    public record GoatInsights
    {
        public List<string> GoatInformation { get; init; }

        public string ProjectedGoatCountInfo { get; init; }
    }
}
