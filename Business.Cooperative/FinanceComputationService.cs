using Model.Cooperative;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Business.Cooperative
{
    public class FinanceComputationService : IFinanceComputationService
    {
        public FinanceComputedResult Compute(
            FinanceComputationInput financeInput,
            IEnumerable<Livestock> soldLivestock)
        {
            ArgumentNullException.ThrowIfNull(financeInput);
            ArgumentNullException.ThrowIfNull(soldLivestock);

            var soldLivestockByMonth = soldLivestock
                .Where(l => l.IsSold && l.SellDate.HasValue)
                .GroupBy(l => (l.SellDate!.Value.Year, l.SellDate!.Value.Month))
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(l => l.Price));

            var expenseResult = BudgetHelper.ComputingExpense(financeInput);

            var profitResult = BudgetHelper.ComputingProfit(
                financeInput,
                soldLivestockByMonth,
                expenseResult.ExpenseByCategoryAndDate);

            return new FinanceComputedResult
            {
                EmployeeCount = expenseResult.EmployeeCount,
                ExpenseByCategory = expenseResult.ExpenseByCategory,
                ExpenseByCategoryAndDate = expenseResult.ExpenseByCategoryAndDate,
                SoldLivestock = soldLivestockByMonth,
                NetProfitByMonth = profitResult.NetProfitByMonth,
                TotalEmployeeSalary = profitResult.TotalEmployeeSalary
            };
        }
    }
}