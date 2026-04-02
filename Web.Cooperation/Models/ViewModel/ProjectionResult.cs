using System.Collections.Generic;

namespace Web.Cooperation.Models.ViewModel
{
    public class ProjectionResult
    {
        public List<ProjectBoard> projectBoardList { get; set; } = new();

        public string totalEmployeeSalaryFormatted { get; set; }
        public string totalExpensesFormatted { get; set; }
        public string totalNetBenefitFormatted { get; set; }
    }

}