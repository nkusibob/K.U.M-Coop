using Model.Cooperative;

namespace Web.Cooperation.Logic
{
    public interface IGoatApplicationService
    {
        GoatComputedResult ComputeGoatData(PeopleCoop peopleCoop);
    }
}
