using KSIA.FormService.Models;
using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.Services
{
    public interface IFormFieldService
    {
        Task<IEnumerable<FormFieldDefinition>> GetFormFieldsAsync(int formId);
        Task<FormFieldDefinition?> GetFormFieldAsync(int id); // Изменили здесь
        Task<FormFieldDefinition> CreateFormFieldAsync(FormFieldCreateRequest request, int userId);
        Task<bool> UpdateFormFieldAsync(int id, FormFieldUpdateRequest request, int userId);
        Task<bool> DeleteFormFieldAsync(int id);
        Task<bool> ReorderFormFieldsAsync(int formId, List<int> fieldIdsInOrder, int userId);
    }

    public class FormFieldCreateRequest
    {
        [Required]
        public required int FormId { get; set; }
        
        [Required]
        public required string FieldName { get; set; }
        
        [Required]
        public required string FieldType { get; set; }
        
        public string? Label { get; set; }
        
        public bool IsRequired { get; set; }
        
        public string? DefaultValue { get; set; }
        
        public FieldValidationRules? ValidationRules { get; set; }
        
        public List<FieldOption>? Options { get; set; }
        
        public string? GroupName { get; set; }
        
        public string? SectionName { get; set; }
    }
    
    public class FormFieldUpdateRequest
    {
        public string? Label { get; set; }
        
        public bool IsRequired { get; set; }
        
        public string? DefaultValue { get; set; }
        
        public FieldValidationRules? ValidationRules { get; set; }
        
        public List<FieldOption>? Options { get; set; }
        
        public string? GroupName { get; set; }
        
        public string? SectionName { get; set; }
        
        public int SortOrder { get; set; }
    }
}