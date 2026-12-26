using BeautyPlanner.Shared.Application.Models;

namespace BeautyPlanner.Web.Models;

// Client service DTOs.

public record CreateClientRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTime? DateOfBirth,
    AddressModel? Address,
    Guid TenantId
);

public record UpdateClientRequest(
    int Id,
    Guid VanityId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTime? DateOfBirth,
    AddressModel? Address,
    Guid TenantId
);

public record ClientResponse(
    int Id,
    Guid VanityId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTime? DateOfBirth,
    AddressModel? Address
);

public record ClientLookupResponse(Guid VanityId, string FirstName, string LastName);
