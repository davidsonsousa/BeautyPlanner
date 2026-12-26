using BeautyPlanner.Web.Models;

namespace BeautyPlanner.Web.Client;

/// <summary>Typed client for the Staff service (staff members, professions, availability periods).</summary>
public class StaffClient : ApiClientBase
{
    public StaffClient(HttpClient http) : base(http) { }

    // Staff members
    public Task<List<StaffMemberResponse>> ListStaffMembersAsync() =>
        GetAsync<List<StaffMemberResponse>>("staff-members");

    public Task<StaffMemberResponse> CreateStaffMemberAsync(CreateStaffMemberRequest request) =>
        PostAsync<CreateStaffMemberRequest, StaffMemberResponse>("staff-members", request);

    public Task<StaffMemberResponse> GetStaffMemberAsync(Guid vanityId) =>
        GetAsync<StaffMemberResponse>($"staff-members/{vanityId}");

    public Task<StaffMemberLookupResponse> GetStaffMemberLookupAsync(Guid vanityId) =>
        GetAsync<StaffMemberLookupResponse>($"staff-members/{vanityId}/lookup");

    public Task UpdateStaffMemberAsync(UpdateStaffMemberRequest request) =>
        PutAsync("staff-members", request);

    public Task DeleteStaffMemberAsync(Guid vanityId) =>
        DeleteAsync($"staff-members/{vanityId}");

    // Availability periods (nested under a staff member)
    public Task<AvailabilityPeriodResponse> CreateAvailabilityPeriodAsync(Guid staffMemberId, CreateAvailabilityPeriodRequest request) =>
        PostAsync<CreateAvailabilityPeriodRequest, AvailabilityPeriodResponse>($"staff-members/{staffMemberId}/availability-periods", request);

    public Task<List<AvailabilityPeriodResponse>> ListAvailabilityPeriodsAsync(Guid staffMemberId) =>
        GetAsync<List<AvailabilityPeriodResponse>>($"staff-members/{staffMemberId}/availability-periods");

    // Professions
    public Task<List<ProfessionResponse>> ListProfessionsAsync() =>
        GetAsync<List<ProfessionResponse>>("professions");

    public Task<ProfessionResponse> CreateProfessionAsync(CreateProfessionRequest request) =>
        PostAsync<CreateProfessionRequest, ProfessionResponse>("professions", request);

    public Task<ProfessionResponse> GetProfessionAsync(Guid vanityId) =>
        GetAsync<ProfessionResponse>($"professions/{vanityId}");

    public Task UpdateProfessionAsync(UpdateProfessionRequest request) =>
        PutAsync("professions", request);

    public Task DeleteProfessionAsync(Guid vanityId) =>
        DeleteAsync($"professions/{vanityId}");

    // Availability periods (flat)
    public Task<List<AvailabilityPeriodResponse>> ListAllAvailabilityPeriodsAsync() =>
        GetAsync<List<AvailabilityPeriodResponse>>("availability-periods");

    public Task<AvailabilityPeriodResponse> GetAvailabilityPeriodAsync(Guid vanityId) =>
        GetAsync<AvailabilityPeriodResponse>($"availability-periods/{vanityId}");

    public Task UpdateAvailabilityPeriodAsync(UpdateAvailabilityPeriodRequest request) =>
        PutAsync("availability-periods", request);

    public Task DeleteAvailabilityPeriodAsync(Guid vanityId) =>
        DeleteAsync($"availability-periods/{vanityId}");
}
