using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Cooperative.Model
{
    public class ProjectBoardFinanceInput
    {
        public List<EmployeeFinanceInput>  Employees { get; set; } = new ();

        public List<StepFinanceInput> Steps { get; set; } = new();


    }
}
