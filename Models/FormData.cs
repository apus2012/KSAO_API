using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.Models
{
    public class FormData : BaseEntity
    {
        public int Id { get; set; }
        
        [Required]
        public int FormId { get; set; }
        
        [Required]
        public required string DataJson { get; set; }
        
        [Required]
        public int CreatedBy { get; set; }
        
        [Required]
        public int UpdatedBy { get; set; }
        
        [Required]
        [MaxLength(20)]
        public required string Status { get; set; } // draft, submitted, approved, rejected
        
        [Required]
        [MaxLength(20)]
        public required string Version { get; set; }
        
        // Navigation properties
        public virtual Form Form { get; set; } = null!;
        
        // Конструктор для инициализации required свойств
        public FormData()
        {
            DataJson = string.Empty;
            Status = "draft";
            Version = string.Empty;
        }
    }
}