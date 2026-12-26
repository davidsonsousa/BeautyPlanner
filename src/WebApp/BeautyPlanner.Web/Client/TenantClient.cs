using BeautyPlanner.Web.Models;

namespace BeautyPlanner.Web.Client;

/// <summary>Typed client for the Tenant service (tenants + salons, all AdminOnly).</summary>
public class TenantClient : ApiClientBase
{
    public TenantClient(HttpClient http) : base(http) { }

    public Task<List<TenantResponse>> ListTenantsAsync() =>
        GetAsync<List<TenantResponse>>("tenants");

    public Task<TenantResponse> CreateTenantAsync(CreateTenantRequest request) =>
        PostAsync<CreateTenantRequest, TenantResponse>("tenants", request);

    public Task<TenantResponse> GetTenantAsync(Guid vanityId) =>
        GetAsync<TenantResponse>($"tenants/{vanityId}");

    public Task UpdateTenantAsync(UpdateTenantRequest request) =>
        PutAsync("tenants", request);

    public Task DeleteTenantAsync(Guid vanityId) =>
        DeleteAsync($"tenants/{vanityId}");

    // Salons
    public Task<List<SalonResponse>> ListSalonsAsync() =>
        GetAsync<List<SalonResponse>>("salons");

    public Task<SalonResponse> CreateSalonAsync(CreateSalonRequest request) =>
        PostAsync<CreateSalonRequest, SalonResponse>("salons", request);

    public Task<SalonResponse> GetSalonAsync(Guid vanityId) =>
        GetAsync<SalonResponse>($"salons/{vanityId}");

    public Task UpdateSalonAsync(UpdateSalonRequest request) =>
        PutAsync("salons", request);

    public Task DeleteSalonAsync(Guid vanityId) =>
        DeleteAsync($"salons/{vanityId}");
}
