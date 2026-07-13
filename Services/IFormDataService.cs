using KSIA.FormService.Models;
using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.Services
{
    public interface IFormDataService
    {
        Task<IEnumerable<FormData>> GetFormDataAsync(FormDataQueryParameters parameters);
        Task<FormData?> GetFormDataAsync(int id); // Изменили здесь
        Task<FormData> CreateFormDataAsync(FormDataCreateRequest request, int userId);
        Task<bool> UpdateFormDataAsync(int id, FormDataUpdateRequest request, int userId);
        Task<bool> DeleteFormDataAsync(int id);
        Task<bool> ChangeStatusAsync(int id, string status, int userId);
    }

    public class FormDataQueryParameters
    {
        public int? FormId { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
    
    public class FormDataCreateRequest
    {
        [Required]
        public required int FormId { get; set; }
        
        [Required]
        public required string DataJson { get; set; }
        
        [Required]
        public required string Version { get; set; }
    }
    
    public class FormDataUpdateRequest
    {
        [Required]
        public required string DataJson { get; set; }
    }
    
    public class FormDataStatusChangeRequest
    {
        [Required]
        public required string Status { get; set; }
        
        public string? Comment { get; set; }
    }
}