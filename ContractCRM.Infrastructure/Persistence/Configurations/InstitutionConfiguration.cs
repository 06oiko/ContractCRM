using ContractCRM.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContractCRM.Infrastructure.Persistence.Configurations;

public sealed class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
{
    public void Configure(EntityTypeBuilder<Institution> builder)
    {
        builder.ToTable("Institutions");

        builder.HasKey(institution => institution.Id);

        builder.Property(institution => institution.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(institution => institution.Code)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(institution => institution.CreatedAt)
            .IsRequired();

        builder.Property(institution => institution.IsDeleted)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasIndex(institution => institution.Code)
            .IsUnique();

        builder.HasQueryFilter(institution => !institution.IsDeleted);
    }
}
