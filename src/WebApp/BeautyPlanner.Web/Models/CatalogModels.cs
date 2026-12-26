namespace BeautyPlanner.Web.Models;

// Catalog service DTOs (treatments + treatment categories).

public record CreateTreatmentRequest(
    string Name,
    string? Description,
    decimal Price,
    int DurationInMinutes,
    Guid SalonId,
    Guid ProfessionId,
    Guid TreatmentCategoryId
);

public record UpdateTreatmentRequest(
    int Id,
    Guid VanityId,
    string Name,
    string? Description,
    decimal Price,
    int DurationInMinutes,
    Guid ProfessionId,
    Guid TreatmentCategoryId
);

public record TreatmentResponse(
    int Id,
    Guid VanityId,
    string Name,
    string? Description,
    decimal Price,
    int DurationInMinutes,
    Guid ProfessionId,
    string TreatmentCategory,
    Guid SalonId
);

public record TreatmentLookupResponse(Guid VanityId, string Name, int DurationInMinutes, Guid ProfessionId, Guid SalonId);

public record CreateTreatmentCategoryRequest(string Name, string? Description);

public record UpdateTreatmentCategoryRequest(int Id, Guid VanityId, string Name, string? Description);

public record TreatmentCategoryResponse(int Id, Guid VanityId, string Name, string? Description);
