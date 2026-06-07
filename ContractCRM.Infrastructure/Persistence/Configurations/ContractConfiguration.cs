using ContractCRM.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContractCRM.Infrastructure.Persistence.Configurations;

public sealed class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.ToTable("Contracts");

        builder.HasKey(contract => contract.Id);

        builder.Property(contract => contract.RegistrationNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(contract => contract.ConclusionDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(contract => contract.ValidFrom)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(contract => contract.TerminationDate)
            .HasColumnType("date")
            .IsRequired(false);

        builder.Property(advisor => advisor.CreatedAt)
            .IsRequired();

        builder.Property(advisor => advisor.IsDeleted)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasOne(contract => contract.InstitutionNavigation)
            .WithMany()
            .HasForeignKey(contract => contract.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.RegistrationNumber)
            .IsUnique();

        builder.HasQueryFilter(contract => !contract.IsDeleted);
    }
}
