using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Cooperative
{
    public class StepFinanceInput
    {
        public int StepCategorieId { get; set; }
        public string StepCategoryName { get; set; } = "";
        public decimal StepBudget { get; set; }
        public DateTime ReviewDate { get; set; }
        public decimal? EmployeeDailySalary { get; set; }
        public int NbreOfDays { get; set; }
    }

}
