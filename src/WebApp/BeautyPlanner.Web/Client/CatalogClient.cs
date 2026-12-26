using BeautyPlanner.Web.Models;

namespace BeautyPlanner.Web.Client;

/// <summary>Typed client for the Catalog service (treatments + treatment categories).</summary>
public class CatalogClient : ApiClientBase
{
    public CatalogClient(HttpClient http) : base(http) { }

    // Treatments
    public Task<List<TreatmentResponse>> ListTreatmentsAsync() =>
        GetAsync<List<TreatmentResponse>>("treatments");

    public Task<TreatmentResponse> CreateTreatmentAsync(CreateTreatmentRequest request) =>
        PostAsync<CreateTreatmentRequest, TreatmentResponse>("treatments", request);

    public Task<TreatmentResponse> GetTreatmentAsync(Guid vanityId) =>
        GetAsync<TreatmentResponse>($"treatments/{vanityId}");

    public Task<TreatmentLookupResponse> GetTreatmentLookupAsync(Guid vanityId) =>
        GetAsync<TreatmentLookupResponse>($"treatments/{vanityId}/lookup");

    public Task UpdateTreatmentAsync(UpdateTreatmentRequest request) =>
        PutAsync("treatments", request);

    public Task DeleteTreatmentAsync(Guid vanityId) =>
        DeleteAsync($"treatments/{vanityId}");

    // Treatment categories
    public Task<List<TreatmentCategoryResponse>> ListCategoriesAsync() =>
        GetAsync<List<TreatmentCategoryResponse>>("treatment-categories");

    public Task<TreatmentCategoryResponse> CreateCategoryAsync(CreateTreatmentCategoryRequest request) =>
        PostAsync<CreateTreatmentCategoryRequest, TreatmentCategoryResponse>("treatment-categories", request);

    public Task<TreatmentCategoryResponse> GetCategoryAsync(Guid vanityId) =>
        GetAsync<TreatmentCategoryResponse>($"treatment-categories/{vanityId}");

    public Task UpdateCategoryAsync(UpdateTreatmentCategoryRequest request) =>
        PutAsync("treatment-categories", request);

    public Task DeleteCategoryAsync(Guid vanityId) =>
        DeleteAsync($"treatment-categories/{vanityId}");
}
