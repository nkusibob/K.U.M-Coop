using Model.Cooperative;
using System.Collections.Generic;

namespace Business.Cooperative
{
    public class FinanceComputedResult
    {
        public int EmployeeCount { get; set; }

        public Dictionary<string, decimal> ExpenseByCategory { get; set; } = new();
        public List<ExpenseByCategoryAndDateModel> ExpenseByCategoryAndDate { get; set; } = new();

        public Dictionary<(int Year, int Month), decimal> SoldLivestock { get; set; } = new();
        public Dictionary<(int Year, int Month), decimal> NetProfitByMonth { get; set; } = new();

        public decimal TotalEmployeeSalary { get; set; }
    }
}