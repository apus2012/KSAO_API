using KSIA.FormService.Data;
using KSIA.FormService.Models;
using Microsoft.EntityFrameworkCore;

namespace KSIA.FormService.Services
{
    public class FormFieldService : IFormFieldService
    {
        private readonly FormDbContext _context;
        private readonly ILogger<FormFieldService> _logger;

        public FormFieldService(FormDbContext context, ILogger<FormFieldService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<FormFieldDefinition>> GetFormFieldsAsync(int formId)
        {
            return await _context.FormFieldDefinitions
                .Where(f => f.FormId == formId)
                .OrderBy(f => f.SortOrder)
                .ThenBy(f => f.Id)
                .ToListAsync();
        }

        public async Task<FormFieldDefinition?> GetFormFieldAsync(int id)
        {
            return await _context.FormFieldDefinitions
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<FormFieldDefinition> CreateFormFieldAsync(FormFieldCreateRequest request, int userId)
        {
            // Check if field with same name already exists for this form
            var existingField = await _context.FormFieldDefinitions
                .FirstOrDefaultAsync(f => f.FormId == request.FormId && f.FieldName == request.FieldName);
            
            if (existingField != null)
            {
                throw new InvalidOperationException($"ѕоле с названием '{request.FieldName}' уже существует в этой форме");
            }
            
            // Get the next sort order
            var maxSortOrder = await _context.FormFieldDefinitions
                .Where(f => f.FormId == request.FormId)
                .MaxAsync(f => (int?)f.SortOrder) ?? 0;
            
            var field = new FormFieldDefinition
            {
                FormId = request.FormId,
                FieldName = request.FieldName,
                FieldType = request.FieldType,
                Label = request.Label,
                IsRequired = request.IsRequired,
                DefaultValue = request.DefaultValue,
                GroupName = request.GroupName,
                SectionName = request.SectionName,
                SortOrder = maxSortOrder + 1
            };
            
            if (request.ValidationRules != null)
            {
                field.SetValidationRules(request.ValidationRules);
            }
            
            if (request.Options != null)
            {
                field.SetOptions(request.Options);
            }
            
            _context.FormFieldDefinitions.Add(field);
            await _context.SaveChangesAsync();
            
            return field;
        }

        public async Task<bool> UpdateFormFieldAsync(int id, FormFieldUpdateRequest request, int userId)
        {
            var field = await _context.FormFieldDefinitions.FindAsync(id);
            
            if (field == null)
            {
                return false;
            }
            
            field.Label = request.Label;
            field.IsRequired = request.IsRequired;
            field.DefaultValue = request.DefaultValue;
            field.GroupName = request.GroupName;
            field.SectionName = request.SectionName;
            field.SortOrder = request.SortOrder;
            
            if (request.ValidationRules != null)
            {
                field.SetValidationRules(request.ValidationRules);
            }
            
            if (request.Options != null)
            {
                field.SetOptions(request.Options);
            }
            
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> DeleteFormFieldAsync(int id)
        {
            var field = await _context.FormFieldDefinitions.FindAsync(id);
            
            if (field == null)
            {
                return false;
            }
            
            _context.FormFieldDefinitions.Remove(field);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> ReorderFormFieldsAsync(int formId, List<int> fieldIdsInOrder, int userId)
        {
            var fields = await _context.FormFieldDefinitions
                .Where(f => f.FormId == formId)
                .ToListAsync();
            
            if (fields.Count != fieldIdsInOrder.Count)
            {
                throw new InvalidOperationException("Invalid field count for reordering");
            }
            
            for (int i = 0; i < fieldIdsInOrder.Count; i++)
            {
                var field = fields.FirstOrDefault(f => f.Id == fieldIdsInOrder[i]);
                if (field != null)
                {
                    field.SortOrder = i + 1;
                }
            }
            
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}