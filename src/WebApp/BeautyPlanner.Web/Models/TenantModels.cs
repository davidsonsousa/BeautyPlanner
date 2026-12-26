using BeautyPlanner.Shared.Application.Models;

namespace BeautyPlanner.Web.Models;

// Tenant service DTOs (tenants + salons).

public record CreateTenantRequest(string Name, string? Description);

public record UpdateTenantRequest(int Id, Guid VanityId, string Name, string? Description);

public record CreateSalonRequest(
    string Name,
    string? Description,
    string Email,
    string PhoneNumber,
    AddressModel Address,
    Guid TenantId
);

public record UpdateSalonRequest(
    int Id,
    Guid VanityId,
    string Name,
    string? Description,
    string Email,
    string PhoneNumber,
    AddressModel Address,
    Guid TenantId
);

public record TenantResponse(int Id, Guid VanityId, string Name, string? Description);

public record SalonResponse(
    int Id,
    Guid VanityId,
    string Name,
    string? Description,
    string Email,
    string PhoneNumber,
    AddressModel Address
);
