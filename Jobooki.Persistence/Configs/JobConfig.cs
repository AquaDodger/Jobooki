using Jobooki.Domain.Entities;
using Jobooki.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jobooki.Persistence.Configs;

public class JobConfig : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Salary)
            .HasColumnType("decimal(18,2)");
        
        builder.Property(x => x.Status)
            .HasDefaultValue(JobStatus.Active);

        builder.Property(x => x.EmploymentType)
            .IsRequired();
        
        builder.HasOne(x => x.Employer)
            .WithMany(x => x.Jobs)
            .HasForeignKey(x => x.EmployerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(x => x.Title);
        
        builder.Property(x => x.Deadline)
            .IsRequired();
    }
}