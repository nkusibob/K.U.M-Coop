using Model.Cooperative;

using System.Collections.Generic;

namespace Business.Cooperative
{
    public interface IFinanceComputationService
    {
        FinanceComputedResult Compute(
            FinanceComputationInput financeComputationInput,
            IEnumerable<Livestock> soldLivestock);
    }
}