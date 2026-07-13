using KSIA.FormService.Data;
using KSIA.FormService.Models;
using Microsoft.EntityFrameworkCore;

namespace KSIA.FormService.Services
{
    public class FormDataService : IFormDataService
    {
        private readonly FormDbContext _context;
        private readonly ILogger<FormDataService> _logger;

        public FormDataService(FormDbContext context, ILogger<FormDataService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<FormData>> GetFormDataAsync(FormDataQueryParameters parameters)
        {
            var query = _context.FormData
                .Include(fd => fd.Form)
                .AsQueryable();
            
            if (parameters.FormId.HasValue)
            {
                query = query.Where(fd => fd.FormId == parameters.FormId.Value);
            }
            
            if (!string.IsNullOrEmpty(parameters.Status))
            {
                query = query.Where(fd => fd.Status == parameters.Status);
            }
            
            return await query
                .OrderByDescending(fd => fd.UpdatedAt)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();
        }

        public async Task<FormData?> GetFormDataAsync(int id)
        {
            return await _context.FormData
                .Include(fd => fd.Form)
                .FirstOrDefaultAsync(fd => fd.Id == id);
        }

        public async Task<FormData> CreateFormDataAsync(FormDataCreateRequest request, int userId)
        {
            // Verify form exists and is active
            var form = await _context.Forms
                .FirstOrDefaultAsync(f => f.Id == request.FormId && f.IsActive);
            
            if (form == null)
            {
                throw new InvalidOperationException($"Форма с ID {request.FormId} не найдена или не активна");
            }
            
            // Verify version matches
            if (form.Version != request.Version)
            {
                throw new InvalidOperationException($"Несоответствие версий формы. Expected: {form.Version}, Provided: {request.Version}");
            }
            
            var formData = new FormData
            {
                FormId = request.FormId,
                DataJson = request.DataJson,
                Version = request.Version,
                Status = "draft",
                CreatedBy = userId,
                UpdatedBy = userId
            };
            
            _context.FormData.Add(formData);
            await _context.SaveChangesAsync();
            
            return formData;
        }

        public async Task<bool> UpdateFormDataAsync(int id, FormDataUpdateRequest request, int userId)
        {
            var formData = await _context.FormData.FindAsync(id);
            
            if (formData == null)
            {
                return false;
            }
            
            // Only allow updates to draft records
            if (formData.Status != "draft")
            {
                throw new InvalidOperationException($"Cannot update form data with status '{formData.Status}'. Only draft records can be updated.");
            }
            
            formData.DataJson = request.DataJson;
            formData.UpdatedBy = userId;
            
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> DeleteFormDataAsync(int id)
        {
            var formData = await _context.FormData.FindAsync(id);
            
            if (formData == null)
            {
                return false;
            }
            
            // Only allow deletion of draft records
            if (formData.Status != "draft")
            {
                throw new InvalidOperationException($"Cannot delete form data with status '{formData.Status}'. Only draft records can be deleted.");
            }
            
            _context.FormData.Remove(formData);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> ChangeStatusAsync(int id, string status, int userId)
        {
            var formData = await _context.FormData.FindAsync(id);
            
            if (formData == null)
            {
                return false;
            }
            
            // Validate status transition
            if (!IsValidStatusTransition(formData.Status, status))
            {
                throw new InvalidOperationException($"Invalid status transition from '{formData.Status}' to '{status}'");
            }
            
            formData.Status = status;
            formData.UpdatedBy = userId;
            
            await _context.SaveChangesAsync();
            
            return true;
        }
        
        private bool IsValidStatusTransition(string currentStatus, string newStatus)
        {
            var validTransitions = new Dictionary<string, List<string>>
            {
                { "draft", new List<string> { "submitted", "deleted" } },
                { "submitted", new List<string> { "approved", "rejected", "draft" } },
                { "approved", new List<string> { "rejected" } },
                { "rejected", new List<string> { "submitted", "draft" } }
            };
            
            return validTransitions.ContainsKey(currentStatus) && 
                   validTransitions[currentStatus].Contains(newStatus);
        }
    }
}