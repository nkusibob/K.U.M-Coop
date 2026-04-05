using Model.Cooperative.Migrations;
using System.Collections.Generic;
using Web.Cooperation.Models.ViewModel;

namespace Model.Cooperative
{
    public class PeopleCoop
    {
        public decimal SumFees { get; set; }
        public decimal InitialInvestiment { get; set; }
        public decimal TotalExpenses { get; set; }

        public List<Membre> PersonList { get; set; } = new();
        public int MembersCount { get; set; }
        public List<ProjectBoard> ProjectBoardList { get; set; } = new();
        public List<OfflineMember> OfflineMembers { get; set; } = new();
        public List<Livestock> Livestocks { get; set; } = new();

        public PeopleCoopComputed Computed { get; set; } = new();
    }

    public class PeopleCoopComputed
    {
        public decimal ManagerSalary { get; set; }
        public decimal TotalEmployeeSalary { get; set; }
        public decimal TotalStepBudget { get; set; }
        public decimal GrandTotal { get; set; }

        public int NumberOfEmployees { get; set; }
        public int EmployeeCount { get; set; }
        public int NumberOfProjects { get; set; }

        public string? TotalProjectExpensesFormatted { get; set; }
        public string? NetBenefitFormatted { get; set; }

        public decimal CurrentBalance { get; set; }
        public decimal TotalBalance { get; set; }

        public Dictionary<(int Year, int Month), decimal> NetProfitByMonth { get; set; } = new();
        public Dictionary<(int Year, int Month), decimal> SoldLivestock { get; set; } = new();

        public List<ExpenseByCategoryAndDateModel> ExpenseByCategoryAndDate { get; set; } = new();
        public Dictionary<string, decimal> ExpenseByCategory { get; set; } = new();

        public string CoopPitch { get; set; } = "";

        public List<string> GoatInformation { get; set; } = new();
        public string ProjectedGoatCountInfo { get; set; } = "";

        public List<LivestockImage> Images { get; set; } = new();
        public List<PersonPicture> PersonImages { get; set; } = new();
    }

    
}