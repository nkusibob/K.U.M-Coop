using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Web.Cooperation.Areas.AdminCoop.Contracts;
using Web.Cooperation.Areas.AdminCoop.Services;
using Web.Cooperation.Models.ViewModel;

public sealed class CoopReadApiClient : ICoopReadApiClient
{
    private readonly HttpClient _httpClient;

    public CoopReadApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CoopDetailsViewModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"api/coop/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var payload = await response.Content
            .ReadFromJsonAsync<CoopDetailsResponseContract>(cancellationToken: cancellationToken);

        if (payload is null)
        {
            return null;
        }

        return new CoopDetailsViewModel
        {
            CoopId = payload.IdCoop,
            CoopTitle = payload.CoopName,
            Projection = new ProjectionSummary
            {
                TotalInvestment = payload.Budget
            }
        };
    }
}