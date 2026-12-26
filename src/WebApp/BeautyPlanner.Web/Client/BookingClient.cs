using BeautyPlanner.Web.Models;

namespace BeautyPlanner.Web.Client;

/// <summary>Typed client for the Booking service (appointments).</summary>
public class BookingClient : ApiClientBase
{
    public BookingClient(HttpClient http) : base(http) { }

    public Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request) =>
        PostAsync<CreateAppointmentRequest, AppointmentResponse>("appointments", request);

    public Task UpdateAsync(UpdateAppointmentRequest request) =>
        PutAsync("appointments", request);

    public Task ConfirmAsync(Guid vanityId) =>
        PutAsync($"appointments/{vanityId}/confirm", new { });

    public Task CancelByClientAsync(Guid vanityId) =>
        PutAsync($"appointments/{vanityId}/cancel-by-client", new { });

    public Task CancelByStaffAsync(Guid vanityId) =>
        PutAsync($"appointments/{vanityId}/cancel-by-staff", new { });

    public Task CompleteAsync(Guid vanityId) =>
        PutAsync($"appointments/{vanityId}/complete", new { });

    public Task<List<AppointmentResponse>> ListAsync() =>
        GetAsync<List<AppointmentResponse>>("appointments");

    public Task<List<AppointmentResponse>> ListByClientAsync(Guid clientVanityId) =>
        GetAsync<List<AppointmentResponse>>($"appointments/client/{clientVanityId}");

    public Task<AppointmentResponse> GetAsync(Guid vanityId) =>
        GetAsync<AppointmentResponse>($"appointments/{vanityId}");
}
