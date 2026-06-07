using ContractCRM.Core.Constants;
using ContractCRM.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContractCRM.Infrastructure.Persistence.Configurations;

public class AdvisorConfiguration : IEntityTypeConfiguration<Advisor>
{
    public void Configure(EntityTypeBuilder<Advisor> builder)
    {
        builder.ToTable("Advisors");

        builder.HasKey(advisor => advisor.Id);

        builder.Property(advisor => advisor.FirstName)
            .HasMaxLength(PersonConstraints.FirstNameMaxLength)
            .IsRequired();

        builder.Property(advisor => advisor.LastName)
            .HasMaxLength(PersonConstraints.LastNameMaxLength)
            .IsRequired();

        builder.Property(advisor => advisor.Email)
            .HasMaxLength(PersonConstraints.EmailMaxLength)
            .IsRequired();

        builder.Property(advisor => advisor.Phone)
            .HasMaxLength(PersonConstraints.PhoneMaxLength)
            .IsRequired();

        builder.Property(advisor => advisor.PersonalNumber)
            .HasMaxLength(PersonConstraints.PersonalNumberMaxLength)
            .IsRequired();

        builder.Property(advisor => advisor.BirthDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(advisor => advisor.CreatedAt)
            .IsRequired();

        builder.Property(advisor => advisor.IsDeleted)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasIndex(advisor => advisor.PersonalNumber)
            .IsUnique();

        builder.HasIndex(advisor => advisor.Email);

        builder.HasIndex(advisor => new
        {
            advisor.LastName,
            advisor.FirstName
        });

        builder.HasQueryFilter(advisor => !advisor.IsDeleted);
    }
}
