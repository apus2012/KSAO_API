using KSIA.FormService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KSIA.FormService.Data.Configurations
{
    public class FormFieldDefinitionConfiguration : IEntityTypeConfiguration<FormFieldDefinition>
    {
        public void Configure(EntityTypeBuilder<FormFieldDefinition> builder)
        {
            builder.ToTable("FormFieldDefinitions");
            
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();
                
            builder.Property(e => e.FormId)
                .IsRequired();
                
            builder.Property(e => e.FieldName)
                .HasMaxLength(100)
                .IsRequired();
                
            builder.Property(e => e.FieldType)
                .HasMaxLength(50)
                .IsRequired();
                
            builder.Property(e => e.Label)
                .HasMaxLength(255);
                
            builder.Property(e => e.GroupName)
                .HasMaxLength(100);
                
            builder.Property(e => e.SectionName)
                .HasMaxLength(100);
                
            builder.HasIndex(e => new { e.FormId, e.FieldName })
                .IsUnique();
                
            builder.HasIndex(e => e.FormId);
                
            builder.HasIndex(e => e.GroupName);
                
            builder.HasIndex(e => e.SectionName);
            
            // Relationships
            builder.HasOne(e => e.Form)
                .WithMany()
                .HasForeignKey(e => e.FormId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}