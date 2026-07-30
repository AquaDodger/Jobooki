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
        
        builder.HasIndex(x => x.Title);
        
        builder.Property(x => x.Deadline)
            .IsRequired();
        
        builder.Property(x => x.Package)
            .HasDefaultValue(JobPackage.Free);

        builder.HasOne(x => x.CompanyBranch)
            .WithMany(x => x.Jobs)
            .HasForeignKey(x => x.CompanyBranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Jobs)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.Company)
            .WithMany(x => x.Jobs)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(x => x.IsFeatured)
            .HasDefaultValue(false);

        builder.Property(x => x.FeaturedUntil)
            .IsRequired(false);
    }
}