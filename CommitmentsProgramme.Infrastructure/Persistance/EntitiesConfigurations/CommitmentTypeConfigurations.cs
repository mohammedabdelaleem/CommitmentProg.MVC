
namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class CommitmentTypeConfigurations : IEntityTypeConfiguration<CommitmentType>
{
    public void Configure(EntityTypeBuilder<CommitmentType> builder)
    {
        builder.HasData(new List<CommitmentType>
        {
            new CommitmentType { Id = 1,  Name = "داخلي", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1)  },
            new CommitmentType { Id = 2,  Name = "خارجي", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1)  },
        });
    }
}

