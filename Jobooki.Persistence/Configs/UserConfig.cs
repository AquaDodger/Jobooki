using Jobooki.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jobooki.Persistence.Configs;

public class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(40);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(40);
        

        builder.HasOne(x => x.Province)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.ProvinceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.City)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.PhoneNumber)
            .IsUnique();
        
        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(11);
        
        builder.HasIndex(x => x.Email)
            .IsUnique();
        
        builder.Property(x => x.BirthDate)
            .HasColumnType("date")
            .IsRequired();
        
        builder.HasOne(x => x.Company)
            .WithMany(x => x.Employers)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.Company)
            .WithMany(x => x.Employers)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
