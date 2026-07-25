
namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class DutyScheduleConfiguration
    : IEntityTypeConfiguration<DutySchedule>
{
    public void Configure(EntityTypeBuilder<DutySchedule> builder)
    {
        builder.HasIndex(x => x.DutyDate)
               .IsUnique();

    

        builder.HasOne(x => x.SeniorOfficer)
            .WithMany()
            .HasForeignKey(x => x.SeniorOfficerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.DutyOfficer)
            .WithMany()
            .HasForeignKey(x => x.DutyOfficerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AssistantDutyOfficer)
            .WithMany()
            .HasForeignKey(x => x.AssistantDutyOfficerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

