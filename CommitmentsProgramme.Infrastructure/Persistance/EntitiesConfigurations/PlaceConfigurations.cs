
namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class PlaceConfigurations : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.HasData(new List<Place>
        {
            new Place { Id = 1, Name = "قاعة 6 أكتوبر", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 2, Name = "قاعة الاجتماعات الرئيسية", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 3, Name = "قاعة المؤتمرات", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 4, Name = "مكتب مدير الجهاز", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 5, Name = "مكتب نائب المدير", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 6, Name = "قاعة التدريب", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 7, Name = "مركز المعلومات", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 8, Name = "مسرح الجهاز", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 9, Name = "ساحة الطابور", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 10, Name = "نادي الضباط", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 11, Name = "نادي ضباط الصف", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
            new Place { Id = 12, Name = "الاستراحة", CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) }
        });
    }
}
