using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace KSIA.FormService.Models
{
    public class FormFieldDefinition : BaseEntity
    {
        public int Id { get; set; }
        
        [Required]
        public int FormId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public required string FieldName { get; set; }
        
        [Required]
        [MaxLength(50)]
        public required string FieldType { get; set; }
        
        [MaxLength(255)]
        public string? Label { get; set; }
        
        public bool IsRequired { get; set; }
        
        public string? DefaultValue { get; set; }
        
        public string? ValidationRulesJson { get; set; }
        
        public string? OptionsJson { get; set; }
        
        public int SortOrder { get; set; }
        
        [MaxLength(100)]
        public string? GroupName { get; set; }
        
        [MaxLength(100)]
        public string? SectionName { get; set; }
        
        // Navigation properties
        public virtual Form Form { get; set; } = null!;
        
        // Конструктор для инициализации required свойств
        public FormFieldDefinition()
        {
            FieldName = string.Empty;
            FieldType = string.Empty;
        }
        
        // Helper methods
        public FieldValidationRules GetValidationRules()
        {
            return string.IsNullOrEmpty(ValidationRulesJson) 
                ? new FieldValidationRules()
                : JsonSerializer.Deserialize<FieldValidationRules>(ValidationRulesJson)!;
        }
        
        public void SetValidationRules(FieldValidationRules rules)
        {
            ValidationRulesJson = JsonSerializer.Serialize(rules);
        }
        
        public List<FieldOption> GetOptions()
        {
            return string.IsNullOrEmpty(OptionsJson) 
                ? new List<FieldOption>()
                : JsonSerializer.Deserialize<List<FieldOption>>(OptionsJson)!;
        }
        
        public void SetOptions(List<FieldOption> options)
        {
            OptionsJson = JsonSerializer.Serialize(options);
        }
    }
    
    public class FieldValidationRules
    {
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public string? Pattern { get; set; }
        public string? ErrorMessage { get; set; }
        
        // Конструктор для инициализации
        public FieldValidationRules()
        {
            Pattern = string.Empty;
            ErrorMessage = string.Empty;
        }
    }
    
    public class FieldOption
    {
        public required string Value { get; set; }
        public required string Label { get; set; }
        public bool IsDefault { get; set; }
        
        // Конструктор для инициализации required свойств
        public FieldOption()
        {
            Value = string.Empty;
            Label = string.Empty;
        }
    }
}