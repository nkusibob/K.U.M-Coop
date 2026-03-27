using Model.Cooperative;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Web.Cooperation.Models;

namespace Web.Cooperation.Helper
{
    public static class BudgetHelper
    {

        public static ProfitResult ComputingProfit(
            PeopleCoop peopleCoop,
            Dictionary<(int Year, int Month), decimal> soldGoats,
            IEnumerable<ExpenseByCategoryAndDateModel> expensesByCategoryAndDate)
        {
            // Group expenses by (Year, Month) inside the method
            var expenseByMonth = expensesByCategoryAndDate
                .GroupBy(item =>
                {
                    // TEMP because item.Month is "MMMM yyyy"
                    var dt = DateTime.ParseExact(item.Month, "MMMM yyyy", CultureInfo.CurrentCulture);
                    return (dt.Year, dt.Month);
                });

            var netProfitByMonth = new Dictionary<string, decimal>();

            foreach (var group in expenseByMonth)
            {
                var key = group.Key;
                var totalExpenses = group.Sum(x => x.Total);
                var totalRevenue = soldGoats.TryGetValue(key, out var rev) ? rev : 0m;

                var monthDate = new DateTime(key.Year, key.Month, 1);
                var label = monthDate.ToString("MMMM yyyy", CultureInfo.CurrentUICulture);

                netProfitByMonth[label] = totalRevenue - totalExpenses;
            }

            // If you really need salary from PeopleCoop:
            var totalEmployeeSalary = peopleCoop.ProjectBoardList
                .SelectMany(pb => pb.Steps)
                .Where(s => s?.Employee != null)
                .Sum(s => s.Employee.DailySalary * s.NbreOfDays);

            return new ProfitResult
            {
                NetProfitByMonth = netProfitByMonth,
                TotalEmployeeSalary = totalEmployeeSalary
            };
        }

        public static ExpenseComputationResult ComputingExpense(PeopleCoop peopleCoop)
        {
            if (peopleCoop == null) throw new ArgumentNullException(nameof(peopleCoop));
            if (peopleCoop.ProjectBoardList == null) throw new ArgumentNullException(nameof(peopleCoop.ProjectBoardList));

            var projectBoards = peopleCoop.ProjectBoardList.Where(pb => pb != null).ToList();

            // Employees count (distinct EmployeeId)
            var employeeCount = projectBoards
                .Where(pb => pb.Employees != null)
                .SelectMany(pb => pb.Employees!)
                .Where(e => e != null)
                .Select(e => e.EmployeeId)
                .Distinct()
                .Count();

            // Flatten steps once (avoid repeating SelectMany)
            var steps = projectBoards
                .Where(pb => pb.Steps != null)
                .SelectMany(pb => pb.Steps!)
                .Where(s => s != null)
                .ToList();

            // Expense calculation rule (kept exactly)
            static decimal StepTotal(Model.Cooperative.StepProject stepProject) =>
                stepProject.StepCategorieId == 3
                    ? stepProject.StepBudget + (stepProject.Employee?.DailySalary ?? 0m)
                    : stepProject.StepBudget;

            // By category
            var expenseByCategory = steps
                .GroupBy(s => s.StepCategorie?.Name ?? "Uncategorized")
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(StepTotal)
                );

            // By category + month
            var expenseByCategoryAndDate = steps
                .GroupBy(s => new
                {
                    Category = s.StepCategorie?.Name ?? "Uncategorized",
                    Month = s.ReviewDate.ToString("MMMM yyyy") // (long-term: store Year/Month, not string)
                })
                .Select(g => new ExpenseByCategoryAndDateModel
                {
                    Category = g.Key.Category,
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
