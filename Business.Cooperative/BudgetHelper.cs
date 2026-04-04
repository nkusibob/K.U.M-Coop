using Model.Cooperative;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Business.Cooperative
{
    public static class BudgetHelper
    {
        public static ProfitResult ComputingProfit(
            FinanceComputationInput financeInput,
            Dictionary<(int Year, int Month), decimal> soldGoats,
            IEnumerable<ExpenseByCategoryAndDateModel> expensesByCategoryAndDate)
        {
            if (financeInput == null) throw new ArgumentNullException(nameof(financeInput));
            if (soldGoats == null) throw new ArgumentNullException(nameof(soldGoats));
            if (expensesByCategoryAndDate == null) throw new ArgumentNullException(nameof(expensesByCategoryAndDate));

            var expenseByMonth = expensesByCategoryAndDate
                .GroupBy(item => (item.Year, item.Month));

            var netProfitByMonth = new Dictionary<(int Year, int Month), decimal>();

            foreach (var group in expenseByMonth)
            {
                var key = group.Key;
                var totalExpenses = group.Sum(x => x.Total);
                var totalRevenue = soldGoats.TryGetValue(key, out var rev) ? rev : 0m;

                netProfitByMonth[key] = totalRevenue - totalExpenses;
            }

            var totalEmployeeSalary = financeInput.ProjectBoards
                .SelectMany(pb => pb.Steps)
                .Sum(s => (s.EmployeeDailySalary ?? 0m) * s.NbreOfDays);

            return new ProfitResult
            {
                NetProfitByMonth = netProfitByMonth,
                TotalEmployeeSalary = totalEmployeeSalary
            };
        }

        public static ExpenseComputationResult ComputingExpense(FinanceComputationInput financeInput)
        {
            if (financeInput == null) throw new ArgumentNullException(nameof(financeInput));
            if (financeInput.ProjectBoards == null) throw new ArgumentNullException(nameof(financeInput.ProjectBoards));

            var projectBoards = financeInput.ProjectBoards
                .Where(pb => pb != null)
                .ToList();

            var employeeCount = projectBoards
                .SelectMany(pb => pb.Employees ?? new List<EmployeeFinanceInput>())
                .Where(e => e != null)
                .Select(e => e.EmployeeId)
                .Distinct()
                .Count();

            var steps = projectBoards
                .SelectMany(pb => pb.Steps ?? new List<StepFinanceInput>())
                .Where(s => s != null)
                .ToList();

            static decimal StepTotal(StepFinanceInput step) =>
                step.StepCategorieId == 3
                    ? step.StepBudget + (step.EmployeeDailySalary ?? 0m)
                    : step.StepBudget;

            var expenseByCategory = steps
                .GroupBy(s => string.IsNullOrWhiteSpace(s.StepCategoryName) ? "Uncategorized" : s.StepCategoryName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(StepTotal));

            var expenseByCategoryAndDate = steps
                .GroupBy(s => new
                {
                    Category = string.IsNullOrWhiteSpace(s.StepCategoryName) ? "Uncategorized" : s.StepCategoryName,
                    Year = s.ReviewDate.Year,
                    Month = s.ReviewDate.Month
                })
                .Select(g => new ExpenseByCategoryAndDateModel
                {
                    Category = g.Key.Category,
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Total = g.Sum(StepTotal)
                })
                .ToList();

            return new ExpenseComputationResult
            {
                EmployeeCount = employeeCount,
                ExpenseByCategory = expenseByCategory,
                ExpenseByCategoryAndDate = expenseByCategoryAndDate
            };
        }
    }
}