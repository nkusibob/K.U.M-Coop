using System.Collections.Generic;

namespace Web.Cooperation.Models
{
    public sealed class ProfitResult
    {
        public Dictionary<string, decimal> NetProfitByMonth { get; init; } = new();
        public decimal TotalEmployeeSalary { get; init; }
    }

}
