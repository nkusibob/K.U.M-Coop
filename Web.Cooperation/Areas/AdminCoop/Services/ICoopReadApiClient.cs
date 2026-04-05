using System.Threading;
using System.Threading.Tasks;
using Web.Cooperation.Models.ViewModel;

namespace Web.Cooperation.Areas.AdminCoop.Services;

/// <summary>
/// Abstraction for coop read operations consumed by MVC controllers.
/// </summary>
public interface ICoopReadApiClient
{
    /// <summary>
    /// Gets coop details by identifier from the REST API.
    /// Returns null when coop is not found.
    /// </summary>
    Task<CoopDetailsViewModel> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}