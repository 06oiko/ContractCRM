using ContractCRM.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContractCRM.Infrastructure.Persistence.Configurations;

public sealed class ContractAdvisorConfiguration : IEntityTypeConfiguration<ContractAdvisor>
{
    public void Configure(EntityTypeBuilder<ContractAdvisor> builder)
    {
        builder.ToTable("ContractAdvisors");

        builder.HasOne(contractAdvisor => contractAdvisor.AdvisorNavigation)
            .WithMany(advisor => advisor.ContractAdvisors)
            .HasForeignKey(contractAdvisor => contractAdvisor.AdvisorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(contractAdvisor => contractAdvisor.ContractNavigation)
            .WithMany(contract => contract.ContractAdvisors)
            .HasForeignKey(contractAdvisor => contractAdvisor.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasKey(contractAdvisor => new
        {
            contractAdvisor.AdvisorId,
            contractAdvisor.ContractId
        });

        builder.Property(x => x.AssignedDate)
        .HasColumnType("date")
        .IsRequired();

        builder.HasQueryFilter(contractAdvisor =>
            !contractAdvisor.AdvisorNavigation.IsDeleted &&
            !contractAdvisor.ContractNavigation.IsDeleted);
    }
}
