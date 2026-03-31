using Model.Cooperative;
using System.Threading.Tasks;

namespace Web.Cooperation.Logic
{
    public interface IGoatApplicationService
    {
        Task<GoatComputedResult> ComputeGoatData(int idCoop);
    }
}
