
namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class BranchConfigurations : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasData(new List<Branch>
        {
            new Branch { Id = 1,  Name = "المشروعات",                IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 2,  Name = "السكرتارية والإدارة المحلية", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 3,  Name = "الشئون الإدارية",           IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 4,  Name = "شئون العاملين",            IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 5,  Name = "الشئون المالية",            IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 6,  Name = "المراجعة",                  IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 7,  Name = "المخازن",                   IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 8,  Name = "المشتريات",                 IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 9,  Name = "النقل والحركة",             IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 10, Name = "الصيانة",                   IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 11, Name = "الأمن",                     IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 12, Name = "الخدمات",                   IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 13, Name = "العلاقات العامة",           IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 14, Name = "الشئون القانونية",          IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Branch { Id = 15, Name = "الحاسب الآلي",              IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) }
        });
    }
}