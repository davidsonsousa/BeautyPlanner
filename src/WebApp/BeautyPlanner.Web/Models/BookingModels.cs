using BeautyPlanner.Shared.Domain.Enums;

namespace BeautyPlanner.Web.Models;

// Booking service DTOs (appointments). TimeRange matches the service value object.

public record TimeRange(DateTime StartTime, DateTime EndTime)
{
    public TimeRange() : this(default, default) { }
}

public record CreateAppointmentRequest(
    TimeRange Period,
    AppointmentStatus Status,
    Guid ClientId,
    Guid StaffMemberId,
    Guid TreatmentId,
    Guid SalonId
);

public record UpdateAppointmentRequest(
    int Id,
    Guid VanityId,
    TimeRange Period,
    AppointmentStatus Status,
    Guid ClientId,
    Guid StaffMemberId,
    Guid TreatmentId,
    Guid SalonId
);

public record AppointmentResponse(
    int Id,
    Guid VanityId,
    TimeRange Period,
    AppointmentStatus Status,
    Guid ClientId,
    Guid StaffMemberId,
    Guid TreatmentId,
    Guid SalonId
);
