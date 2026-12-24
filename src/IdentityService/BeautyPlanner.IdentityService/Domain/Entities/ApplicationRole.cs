namespace BeautyPlanner.IdentityService.Domain.Entities;

public class ApplicationRole : IdentityRole
{
    public Guid VanityId { get; set; }

    public string? Description { get; set; }

    public ApplicationRole()
    {
        VanityId = Guid.NewGuid();
    }

    public ApplicationRole(string name, string? description = null) : base(name)
    {
        VanityId = Guid.NewGuid();
        Description = description;
    }
}
