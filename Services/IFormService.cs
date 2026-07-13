using KSIA.FormService.Models;
using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.Services
{
    public interface IFormService
    {
        Task<IEnumerable<Form>> GetFormsAsync(FormQueryParameters parameters);
        Task<Form?> GetFormAsync(int id); // Изменили здесь
        Task<Form> CreateFormAsync(FormCreateRequest request, int userId);
        Task<bool> UpdateFormAsync(int id, FormUpdateRequest request, int userId);
        Task<bool> DeleteFormAsync(int id);
        Task<IEnumerable<FormVersion>> GetFormVersionsAsync(int formId);
        Task<FormVersion?> GetFormVersionAsync(int formId, string version); // И здесь
    }

    public class FormQueryParameters
    {
        public string? Name { get; set; }
        public bool? IsActive { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
    
    public class FormCreateRequest
    {
        [Required]
        public required string Name { get; set; }
        
        public string? Description { get; set; }
        
        [Required]
        public required string StructureJson { get; set; }
    }
    
    public class FormUpdateRequest
    {
        [Required]
        public required string Name { get; set; }
        
        public string? Description { get; set; }
        
        [Required]
        public required string StructureJson { get; set; }
        
        public string? ChangesDescription { get; set; }
    }
}