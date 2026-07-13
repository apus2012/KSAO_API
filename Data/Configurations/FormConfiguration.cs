using KSIA.FormService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KSIA.FormService.Data.Configurations
{
    public class FormConfiguration : IEntityTypeConfiguration<Form>
    {
        public void Configure(EntityTypeBuilder<Form> builder)
        {
            builder.ToTable("Forms");
            
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();
                
            builder.Property(e => e.Name)
                .HasMaxLength(255)
                .IsRequired();
                
            builder.Property(e => e.Description)
                .HasMaxLength(1000);
                
            builder.Property(e => e.Version)
                .HasMaxLength(20)
                .IsRequired();
                
            builder.Property(e => e.CreatedAt)
                .IsRequired();
                
            builder.Property(e => e.UpdatedAt)
                .IsRequired();
                
            builder.Property(e => e.IsActive)
                .HasDefaultValue(true);
                
            builder.HasIndex(e => e.Name)
                .IsUnique();
                
            builder.HasIndex(e => new { e.IsActive, e.Name });
            
            // Relationships
            builder.HasMany(e => e.Versions)
                .WithOne(e => e.Form)
                .HasForeignKey(e => e.FormId)
                .OnDelete(DeleteBehavior.Cascade);
                
            builder.HasMany(e => e.FormData)
                .WithOne(e => e.Form)
                .HasForeignKey(e => e.FormId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}