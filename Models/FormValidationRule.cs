using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.Models
{
    public class FormValidationRule : BaseEntity
    {
        public int Id { get; set; }
        
        [Required]
        public int FormId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public required string RuleName { get; set; }
        
        [Required]
        public required string Expression { get; set; }
        
        [MaxLength(500)]
        public string? ErrorMessage { get; set; }
        
        [MaxLength(1000)]
        public string? DependentFields { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public int ExecutionOrder { get; set; }
        
        // Navigation properties
        public virtual Form Form { get; set; } = null!;
        
        // Конструктор для инициализации required свойств
        public FormValidationRule()
        {
            RuleName = string.Empty;
            Expression = string.Empty;
        }
    }
}