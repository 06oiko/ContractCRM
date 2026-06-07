using ContractCRM.Core.Constants;
using ContractCRM.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContractCRM.Infrastructure.Persistence.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");

        builder.HasKey(client => client.Id);

        builder.Property(client => client.FirstName)
            .HasMaxLength(PersonConstraints.FirstNameMaxLength)
            .IsRequired();

        builder.Property(client => client.LastName)
            .HasMaxLength(PersonConstraints.LastNameMaxLength)
            .IsRequired();

        builder.Property(client => client.Email)
            .HasMaxLength(PersonConstraints.EmailMaxLength)
            .IsRequired();

        builder.Property(client => client.Phone)
            .HasMaxLength(PersonConstraints.PhoneMaxLength)
            .IsRequired();

        builder.Property(client => client.PersonalNumber)
            .HasMaxLength(PersonConstraints.PersonalNumberMaxLength)
            .IsRequired();

        builder.Property(client => client.BirthDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(client => client.CreatedAt)
            .IsRequired();

        builder.Property(client => client.IsDeleted)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasIndex(client => client.PersonalNumber)
            .IsUnique();

        builder.HasIndex(client => client.Email);

        builder.HasIndex(client => new
        {
            client.LastName,
            client.FirstName
        });

        builder.HasQueryFilter(client => !client.IsDeleted);

        builder.HasMany(client => client.Contracts)
            .WithOne(contract => contract.ClientNavigation)
            .HasForeignKey(contract => contract.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
