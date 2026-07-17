using Jobooki.Domain.Entities;
using Jobooki.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jobooki.Persistence.Configs;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Status)
            .HasDefaultValue(OrderStatus.Pending);

        builder.HasOne(x => x.Company)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Job)
            .WithOne(x => x.Order)
            .HasForeignKey<Order>(x => x.JobId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}