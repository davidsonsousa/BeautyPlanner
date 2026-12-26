using BeautyPlanner.Shared.Application.Models;

namespace BeautyPlanner.Web.Models;

// Staff service DTOs (staff members, professions, availability periods).

public record CreateStaffMemberRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    Guid ProfessionId,
    DateTime? DateOfBirth,
    AddressModel? Address,
    Guid SalonId
);

public record UpdateStaffMemberRequest(
    int Id,
    Guid VanityId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    Guid ProfessionId,
    DateTime? DateOfBirth,
    AddressModel? Address,
    Guid SalonId
);

public record StaffMemberResponse(
    int Id,
    Guid VanityId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string ProfessionName,
    DateTime? DateOfBirth,
    AddressModel? Address
);

public record StaffMemberLookupResponse(
    Guid VanityId,
    string FirstName,
    string LastName,
    Guid ProfessionId,
    List<AvailabilityPeriodResponse> AvailabilityPeriods
);

public record CreateProfessionRequest(string Name, string? Description);

public record UpdateProfessionRequest(int Id, Guid VanityId, string Name, string? Description);

public record ProfessionResponse(int Id, Guid VanityId, string Name, string? Description);

public record CreateAvailabilityPeriodRequest(DayOfWeek DayOfWeek, TimeSpan StartTime, TimeSpan EndTime);

public record UpdateAvailabilityPeriodRequest(
    Guid VanityId,
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime,
    Guid StaffMemberId
);

public record AvailabilityPeriodResponse(int Id, Guid VanityId, DayOfWeek DayOfWeek, TimeSpan StartTime, TimeSpan EndTime);
