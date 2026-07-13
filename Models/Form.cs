using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KSIA.FormService.Models
{
    public class Form : BaseEntity
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(255)]
        public required string Name { get; set; }
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        [Required]
        [MaxLength(20)]
        public required string Version { get; set; }
        
        [Required]
        public required string StructureJson { get; set; }
        
        public bool IsActive { get; set; } = true;

        // Navigation properties

        [JsonIgnore]
        public virtual ICollection<FormVersion> Versions { get; set; } = new List<FormVersion>();
        [JsonIgnore]
        public virtual ICollection<FormData> FormData { get; set; } = new List<FormData>();
        
        // Helper methods
        public FormStructure GetStructure()
        {
            return JsonSerializer.Deserialize<FormStructure>(StructureJson) ?? new FormStructure();
        }
        
        public void SetStructure(FormStructure structure)
        {
            StructureJson = JsonSerializer.Serialize(structure);
        }
    }
    
    public class FormStructure
    {
        public List<FormField> Fields { get; set; } = new List<FormField>();
        public List<FormGroup> Groups { get; set; } = new List<FormGroup>();
        public List<FormSection> Sections { get; set; } = new List<FormSection>();
    }
    
    public class FormField
    {
        public required string Id { get; set; }
        public required string Type { get; set; }
        public required string Label { get; set; }
        public bool Required { get; set; }
        public object? DefaultValue { get; set; }
        public FormValidation? Validation { get; set; }
        public FormUI? UI { get; set; }
    }
    
    public class FormValidation
    {
        public string? Regex { get; set; }
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public string? CustomMessage { get; set; }
    }
    
    public class FormUI
    {
        public string? Hint { get; set; }
        public string? Width { get; set; }
        public string? Placeholder { get; set; }
    }
    
    public class FormGroup
    {
        public required string Id { get; set; }
        public required string Type { get; set; }
        public required string Label { get; set; }
        public List<string> Fields { get; set; } = new List<string>();
        public bool Repeatable { get; set; }
        public FormUI? UI { get; set; }
    }
    
    public class FormSection
    {
        public required string Id { get; set; }
        public required string Label { get; set; }
        public List<string> Fields { get; set; } = new List<string>();
    }
}