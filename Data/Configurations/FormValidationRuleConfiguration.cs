using KSIA.FormService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KSIA.FormService.Data.Configurations
{
    public class FormValidationRuleConfiguration : IEntityTypeConfiguration<FormValidationRule>
    {
        public void Configure(EntityTypeBuilder<FormValidationRule> builder)
        {
            builder.ToTable("FormValidationRules");
            
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();
                
            builder.Property(e => e.FormId)
                .IsRequired();
                
            builder.Property(e => e.RuleName)
                .HasMaxLength(100)
                .IsRequired();
                
            builder.Property(e => e.ErrorMessage)
                .HasMaxLength(500);
                
            builder.Property(e => e.DependentFields)
                .HasMaxLength(1000);
                
            builder.HasIndex(e => new { e.FormId, e.RuleName })
                .IsUnique();
                
            builder.HasIndex(e => e.FormId);
                
            builder.HasIndex(e => e.IsActive);
            
            // Relationships
            builder.HasOne(e => e.Form)
                .WithMany()
                .HasForeignKey(e => e.FormId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}