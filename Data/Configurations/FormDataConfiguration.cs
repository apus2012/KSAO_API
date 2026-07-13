using KSIA.FormService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KSIA.FormService.Data.Configurations
{
    public class FormDataConfiguration : IEntityTypeConfiguration<FormData>
    {
        public void Configure(EntityTypeBuilder<FormData> builder)
        {
            builder.ToTable("FormData");
            
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();
                
            builder.Property(e => e.FormId)
                .IsRequired();
                
            builder.Property(e => e.DataJson)
                .IsRequired();
                
            builder.Property(e => e.CreatedAt)
                .IsRequired();
                
            builder.Property(e => e.UpdatedAt)
                .IsRequired();
                
            builder.Property(e => e.CreatedBy)
                .IsRequired();
                
            builder.Property(e => e.UpdatedBy)
                .IsRequired();
                
            builder.Property(e => e.Status)
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("draft");
                
            builder.Property(e => e.Version)
                .HasMaxLength(20)
                .IsRequired();
                
            builder.HasIndex(e => new { e.FormId, e.Status });
                
            builder.HasIndex(e => e.CreatedAt);
                
            builder.HasIndex(e => e.UpdatedAt);
        }
    }
}