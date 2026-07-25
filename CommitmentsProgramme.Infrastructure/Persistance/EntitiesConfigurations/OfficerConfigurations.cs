
using CommitmentsProgramme.Common;

namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class OfficerConfigurations : IEntityTypeConfiguration<Officer>
{
	public void Configure(EntityTypeBuilder<Officer> builder)
	{

        builder.HasData(
       // ===== العقيد =====
       new Officer { Id = 1, Name = "محمد صبحي هنداوي", RankId = 3, MilitaryRank = MilitaryRank.Aqid, PhoneNumber = "01000000001", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 2, Name = "وائل عماد جميل", RankId = 3, MilitaryRank = MilitaryRank.Aqid, PhoneNumber = "01000000002", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 3, Name = "محمد محمد سيد فراج", RankId = 3, MilitaryRank = MilitaryRank.Aqid, PhoneNumber = "01000000003", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 4, Name = "أحمد إبراهيم حلمي طنطاوي", RankId = 3, MilitaryRank = MilitaryRank.Aqid, PhoneNumber = "01000000004", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 5, Name = "أحمد حسن محمد سعد", RankId = 3, MilitaryRank = MilitaryRank.Aqid, PhoneNumber = "01000000005", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== المقدم =====
       new Officer { Id = 6, Name = "معز أحمد محمد", RankId = 4, MilitaryRank = MilitaryRank.Moqadim, PhoneNumber = "01000000006", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 7, Name = "عبدالمنعم مصطفى عبدالمنعم", RankId = 4, MilitaryRank = MilitaryRank.Moqadim, PhoneNumber = "01000000007", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 8, Name = "محمد محروس عبدالمقصود", RankId = 4, MilitaryRank = MilitaryRank.Moqadim, PhoneNumber = "01000000008", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 9, Name = "مصطفى محمد زكي", RankId = 4, MilitaryRank = MilitaryRank.Moqadim, PhoneNumber = "01000000009", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== الرائد =====
       new Officer { Id = 10, Name = "كريم محمد عبدالوهاب", RankId = 5, MilitaryRank = MilitaryRank.Raid, PhoneNumber = "01000000010", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 11, Name = "محمود حلمي أحمد", RankId = 5, MilitaryRank = MilitaryRank.Raid, PhoneNumber = "01000000011", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 12, Name = "وليد محمد علي", RankId = 5, MilitaryRank = MilitaryRank.Raid, PhoneNumber = "01000000012", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 13, Name = "أحمد إبراهيم أحمد", RankId = 5, MilitaryRank = MilitaryRank.Raid, PhoneNumber = "01000000013", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 14, Name = "درويش السيد عيد", RankId = 5, MilitaryRank = MilitaryRank.Raid, PhoneNumber = "01000000014", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== النقيب =====
       new Officer { Id = 15, Name = "محمد صبري محمود", RankId = 6, MilitaryRank = MilitaryRank.Naqib, PhoneNumber = "01000000015", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 16, Name = "السيد عبدالله إمام", RankId = 6, MilitaryRank = MilitaryRank.Naqib, PhoneNumber = "01000000016", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== الملازم أول =====
       new Officer { Id = 17, Name = "محمد خالد عبدالمنعم", RankId = 7, MilitaryRank = MilitaryRank.MolazenA, PhoneNumber = "01000000017", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 18, Name = "عبدالحميد علي فياض", RankId = 7, MilitaryRank = MilitaryRank.MolazenA, PhoneNumber = "01000000018", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== الملازم =====
       new Officer { Id = 19, Name = "محمد عبدالعظيم تمراز", RankId = 8, MilitaryRank = MilitaryRank.Molazen, PhoneNumber = "01000000019", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== المساعد أول =====
       new Officer { Id = 20, Name = "السعيد السيد إمبابي", RankId = 9, MilitaryRank = MilitaryRank.MosaeedA, PhoneNumber = "01000000020", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== المساعد =====
       new Officer { Id = 21, Name = "أحمد عبدالحي أحمد", RankId = 10, MilitaryRank = MilitaryRank.Mosaeed, PhoneNumber = "01000000021", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 22, Name = "السعودي عبدالله السعودي", RankId = 10, MilitaryRank = MilitaryRank.Mosaeed, PhoneNumber = "01000000022", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 23, Name = "أحمد إبراهيم الحنفي", RankId = 10, MilitaryRank = MilitaryRank.Mosaeed, PhoneNumber = "01000000023", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 24, Name = "محمد عبدالفتاح نجلة", RankId = 10, MilitaryRank = MilitaryRank.Mosaeed, PhoneNumber = "01000000024", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 25, Name = "محمد عبدالله محمود", RankId = 10, MilitaryRank = MilitaryRank.Mosaeed, PhoneNumber = "01000000025", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== الرقيب أول =====
       new Officer { Id = 26, Name = "أحمد واصل محمد", RankId = 11, MilitaryRank = MilitaryRank.RaqeebA, PhoneNumber = "01000000026", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 27, Name = "عبدالسميع محمود محمد", RankId = 11, MilitaryRank = MilitaryRank.RaqeebA, PhoneNumber = "01000000027", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },
       new Officer { Id = 28, Name = "حسين يوسف حميدة", RankId = 11, MilitaryRank = MilitaryRank.RaqeebA, PhoneNumber = "01000000028", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) },

       // ===== الرقيب =====
       new Officer { Id = 29, Name = "محمد رأفت معوض", RankId = 12, MilitaryRank = MilitaryRank.Raqeeb, PhoneNumber = "01000000029", IsActive = true, CreatedBy = "Admin", CreatedDate = new DateTime(2026, 1, 1) }
   );
    }
}


