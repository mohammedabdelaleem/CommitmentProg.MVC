
namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class RankConfigurations : IEntityTypeConfiguration<Rank>
{
    public void Configure(EntityTypeBuilder<Rank> builder)
    {
        builder.HasData(new List<Rank>
        {
            new Rank { Id = 1,  Name = "لواء",      IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 2,  Name = "عميد",      IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 3,  Name = "عقيد",      IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 4,  Name = "مقدم",      IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 5,  Name = "رائد",      IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 6,  Name = "نقيب",      IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 7,  Name = "ملازم أول", IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 8,  Name = "ملازم",     IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 9,  Name = "مساعد أول", IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 10, Name = "مساعد",     IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Rank { Id = 11, Name = "رقيب أول",  IsActive = true },
            new Rank { Id = 12, Name = "رقيب",      IsActive = true , CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) }
        });
    }
}

