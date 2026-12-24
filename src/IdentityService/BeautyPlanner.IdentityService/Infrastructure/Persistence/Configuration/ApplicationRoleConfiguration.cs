namespace BeautyPlanner.IdentityService.Infrastructure.Persistence.Configuration;

public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> b)
    {
        // Indexes
        b.HasIndex(model => model.VanityId)
            .IsUnique();
    }
}
