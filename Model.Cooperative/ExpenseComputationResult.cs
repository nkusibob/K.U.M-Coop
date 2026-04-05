
using System.Collections.Generic;

namespace Model.Cooperative
{
    public class ExpenseComputationResult
    {
        public int EmployeeCount { get; set; }

        public Dictionary<string, decimal> ExpenseByCategory { get; set; }
            = new();

        public List<ExpenseByCategoryAndDateModel> ExpenseByCategoryAndDate { get; set; }
            = new();
    }
}