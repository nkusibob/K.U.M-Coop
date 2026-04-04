using Model.Cooperative;

namespace Business.Cooperative
{
    public class FinanceRequestDto
    {
        public FinanceComputationInput FinanceInput { get; set; }
        public List<Livestock> SoldLivestock { get; set; }
        public List<ExpenseByCategoryAndDateModel> Expenses { get; set; }
    }
}