namespace BeautyPlanner.IdentityService.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public Guid VanityId { get; set; }

    public ApplicationUser()
    {
        VanityId = Guid.NewGuid();
    }
}
