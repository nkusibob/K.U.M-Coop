using Model.Cooperative;
using Model.Cooperative.Model;
using System;
using System.Linq;

namespace Web.Cooperation.Helper
{
    public static class MapToFinanceInput
    {
        public static FinanceComputationInput Map(PeopleCoop peopleCoop)
        {
            ArgumentNullException.ThrowIfNull(peopleCoop);

            return new FinanceComputationInput
            {
                ProjectBoards = peopleCoop.ProjectBoardList.Select(pb => new ProjectBoardFinanceInput
                {
                    Employees = pb.Employees.Select(e => new EmployeeFinanceInput
                    {
                        EmployeeId = e.EmployeeId
                    }).ToList(),

                    Steps = pb.Steps.Select(s => new StepFinanceInput
                    {
                        StepCategorieId = s.StepCategorieId,
                        StepCategoryName = s.Description,
                        StepBudget = s.StepBudget,
                        ReviewDate = s.ReviewDate,
                        EmployeeDailySalary = s.Employee?.DailySalary,
                        NbreOfDays = s.NbreOfDays
                    }).ToList()
                }).ToList()
            };
        }
    }
}