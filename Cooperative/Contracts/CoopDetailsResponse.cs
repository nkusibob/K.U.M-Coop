namespace Cooperative.Contracts;

/// <summary>
/// Stable read contract returned by the Coop API for a single cooperative.
/// Keep this DTO small, explicit, and client-safe.
/// </summary>
/// <param name="IdCoop">Unique cooperative identifier.</param>
/// <param name="CoopName">Display name of the cooperative.</param>
/// <param name="Budget">Current cooperative budget snapshot.</param>
public sealed record CoopDetailsResponse(int IdCoop, string CoopName, decimal Budget);