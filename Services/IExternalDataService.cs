using KSIA.FormService.DTOs;
using KSIA.FormService.Models;

namespace KSIA.FormService.Services
{
    public interface IExternalDataService
    {
        // Методы для формы 7 
        Task<ExtForm7ResponseDto> GetForm7DataAsync(DateTime date);
        Task<IEnumerable<ExtForm7Data>> GetForm7DataRangeAsync(DateTime startDate, DateTime endDate);
        Task<bool> CheckExternalTableExistsAsync();
        Task<IEnumerable<DateTime>> GetAvailableDatesAsync(int limit = 100);

        // методы для формы 16
        Task<ExtForm16ResponseDto> GetForm16DataAsync(DateTime date);
        Task<IEnumerable<ExtForm16Data>> GetForm16DataRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<ExtForm16RangeResponseDto>> GetForm16DataWithCalculationsAsync(DateTime startDate, DateTime endDate);
        Task<bool> CheckForm16TableExistsAsync();

        // методы для формы 22
        Task<ExtForm22ResponseDto> GetForm22DataAsync(DateTime date);
        Task<IEnumerable<ExtForm22Data>> GetForm22DataRawAsync(DateTime date);
        Task<bool> CheckForm22TableExistsAsync();
        Task<IEnumerable<DateTime>> GetForm22AvailableDatesAsync(int limit = 100);

        // Общие методы
        Task<IEnumerable<DateTime>> GetForm16AvailableDatesAsync(int limit = 100);
        Task<CombinedFormDataDto> GetCombinedFormsDataAsync(DateTime date);
        Task<AllFormsHealthDto> CheckAllFormsHealthAsync();
    }

    public class CombinedFormDataDto
    {
        public DateTime Date { get; set; }
        public ExtForm7ResponseDto? Form7Data { get; set; }
        public ExtForm16ResponseDto? Form16Data { get; set; }
        public CombinedSummary Summary { get; set; } = null!;
    }

    public class CombinedSummary
    {
        public decimal TotalMassBothForms { get; set; }
        public decimal TotalTurnoverBothForms { get; set; }
        public bool IsComplete { get; set; }
    }

    public class AllFormsHealthDto
    {
        public FormHealthInfo Form7 { get; set; } = new();
        public FormHealthInfo Form16 { get; set; } = new();
        public FormHealthInfo Form22 { get; set; } = new();
        public DateTime CheckedAt { get; set; }
        public bool AllHealthy { get; set; }
    }

    public class FormHealthInfo
    {
        public string TableName { get; set; } = string.Empty;
        public bool Exists { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}