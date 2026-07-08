using Jobooki.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jobooki.Persistence.Configs;

public class AttachmentConfig : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Extension)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasOne(x => x.Resume)
            .WithOne(x => x.Attachment)
            .HasForeignKey<Attachment>(x => x.ResumeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}