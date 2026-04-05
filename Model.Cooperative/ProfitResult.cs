using System.Collections.Generic;

namespace Model.Cooperative
{
    public class ProfitResult
    {
        public Dictionary<(int Year, int Month), decimal> NetProfitByMonth { get; set; }
            = new();

        public decimal TotalEmployeeSalary { get; set; }
    }
}