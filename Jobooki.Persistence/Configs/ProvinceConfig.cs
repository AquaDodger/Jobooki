using Jobooki.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jobooki.Persistence.Configs;

public class ProvinceConfig : IEntityTypeConfiguration<Province>
{
    public void Configure(EntityTypeBuilder<Province> builder)
    { 
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(30);
        
        builder.HasIndex(x => x.Name)
            .IsUnique();
    }
}