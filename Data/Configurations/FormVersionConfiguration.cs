using KSIA.FormService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KSIA.FormService.Data.Configurations
{
    public class FormVersionConfiguration : IEntityTypeConfiguration<FormVersion>
    {
        public void Configure(EntityTypeBuilder<FormVersion> builder)
        {
            builder.ToTable("FormVersions");
            
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();
                
            builder.Property(e => e.Version)
                .HasMaxLength(20)
                .IsRequired();
                
            builder.Property(e => e.ChangesDescription)
                .HasMaxLength(500);
                
            builder.Property(e => e.CreatedAt)
                .IsRequired();
                
            builder.Property(e => e.CreatedBy)
                .IsRequired();
                
            builder.HasIndex(e => new { e.FormId, e.Version })
                .IsUnique();
        }
    }
}