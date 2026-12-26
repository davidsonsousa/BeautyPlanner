using BeautyPlanner.Web.Models;

namespace BeautyPlanner.Web.Client;

/// <summary>Typed client for the Client service (end-client records).</summary>
public class ClientsClient : ApiClientBase
{
    public ClientsClient(HttpClient http) : base(http) { }

    public Task<List<ClientResponse>> ListAsync() =>
        GetAsync<List<ClientResponse>>("clients");

    public Task<ClientResponse> CreateAsync(CreateClientRequest request) =>
        PostAsync<CreateClientRequest, ClientResponse>("clients", request);

    public Task<ClientResponse> GetAsync(Guid vanityId) =>
        GetAsync<ClientResponse>($"clients/{vanityId}");

    public Task<ClientLookupResponse> LookupAsync(Guid vanityId) =>
        GetAsync<ClientLookupResponse>($"clients/{vanityId}/lookup");

    public Task UpdateAsync(UpdateClientRequest request) =>
        PutAsync("clients", request);

    public Task DeleteAsync(Guid vanityId) =>
        DeleteAsync($"clients/{vanityId}");
}
