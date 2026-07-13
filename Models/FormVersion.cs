using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KSIA.FormService.Models
{
    public class FormVersion : BaseEntity
    {
        public int Id { get; set; }
        
        [Required]
        public int FormId { get; set; }
        
        [Required]
        [MaxLength(20)]
        public required string Version { get; set; }
        
        [Required]
        public required string StructureJson { get; set; }
        
        [MaxLength(500)]
        public string? ChangesDescription { get; set; }
        
        [Required]
        public int CreatedBy { get; set; }

        // Navigation properties
        [JsonIgnore]
        public virtual Form Form { get; set; } = null!; // Используем null! для навигационных свойств
        
        // Конструктор для обеспечения инициализации required свойств
        public FormVersion()
        {
            // Инициализация required свойств через конструктор
            Version = string.Empty;
            StructureJson = string.Empty;
        }
    }
}