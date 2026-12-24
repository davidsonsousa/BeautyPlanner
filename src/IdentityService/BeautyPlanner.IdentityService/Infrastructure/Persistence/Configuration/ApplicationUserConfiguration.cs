namespace BeautyPlanner.IdentityService.Infrastructure.Persistence.Configuration;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> b)
    {
        // Indexes
        b.HasIndex(model => model.VanityId)
            .IsUnique();
    }
}
