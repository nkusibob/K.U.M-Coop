using Model.Cooperative;

namespace Cooperative.Controllers
{
    public class FinanceRequestDto
    {
        public FinanceComputationInput FinanceInput { get; internal set; }
        public List<Livestock> SoldLivestock { get; internal set; }
        public List<ExpenseByCategoryAndDateModel> Expenses { get; internal set; }
    }
}