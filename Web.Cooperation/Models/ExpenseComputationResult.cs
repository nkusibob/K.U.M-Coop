using Model.Cooperative;
using System.Collections.Generic;

namespace Web.Cooperation.Models
{
    public sealed class ExpenseComputationResult
    {
        public int EmployeeCount { get; init; }

        public Dictionary<string, decimal> ExpenseByCategory { get; init; }
            = new();

        public List<ExpenseByCategoryAndDateModel> ExpenseByCategoryAndDate { get; init; }
            = new();
    }

}
