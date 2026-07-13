using KSIA.FormService.Data;
using KSIA.FormService.Models;
using Microsoft.EntityFrameworkCore;


namespace KSIA.FormService.Services
{
    public class FormService : IFormService
    {
        private readonly FormDbContext _context;
        private readonly ILogger<FormService> _logger;

        public FormService(FormDbContext context, ILogger<FormService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Form>> GetFormsAsync(FormQueryParameters parameters)
        {
            var query = _context.Forms.AsQueryable();
            
            if (!string.IsNullOrEmpty(parameters.Name))
            {
                query = query.Where(f => f.Name.Contains(parameters.Name));
            }
            
            if (parameters.IsActive.HasValue)
            {
                query = query.Where(f => f.IsActive == parameters.IsActive.Value);
            }
            
            return await query
                .OrderBy(f => f.Name)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();
        }

        public async Task<Form?> GetFormAsync(int id)
        {
            return await _context.Forms
                .Include(f => f.Versions)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        //public async Task<Form> CreateFormAsync(FormCreateRequest request, int userId)
        //{
        //    using var transaction = await _context.Database.BeginTransactionAsync();

        //    try
        //    {
        //        // Check if form with same name already exists
        //        var existingForm = await _context.Forms
        //            .FirstOrDefaultAsync(f => f.Name == request.Name);

        //        if (existingForm != null)
        //        {
        //            throw new InvalidOperationException($"Форма с названием '{request.Name}' уже существует!");
        //        }

        //        var form = new Form
        //        {
        //            Name = request.Name,
        //            Description = request.Description,
        //            Version = "1.0",
        //            StructureJson = request.StructureJson,
        //            IsActive = true
        //        };

        //        _context.Forms.Add(form);
        //        await _context.SaveChangesAsync();

        //        // Create first version
        //        var formVersion = new FormVersion
        //        {
        //            FormId = form.Id,
        //            Version = form.Version,
        //            StructureJson = form.StructureJson,
        //            ChangesDescription = "Initial version",
        //            CreatedBy = userId
        //        };

        //        _context.FormVersions.Add(formVersion);
        //        await _context.SaveChangesAsync();

        //        await transaction.CommitAsync();

        //        return form;
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}

        public async Task<Form> CreateFormAsync(FormCreateRequest request, int userId)
        {
            try
            {
                // Check if form with same name already exists
                var existingForm = await _context.Forms
                    .FirstOrDefaultAsync(f => f.Name == request.Name);

                if (existingForm != null)
                {
                    throw new InvalidOperationException($"Form with name '{request.Name}' already exists");
                }

                var form = new Form
                {
                    Name = request.Name,
                    Description = request.Description,
                    Version = "1.0",
                    StructureJson = request.StructureJson,
                    IsActive = true
                };

                _context.Forms.Add(form);
                await _context.SaveChangesAsync(); // Первое сохранение - создаем форму

                // Create first version
                var formVersion = new FormVersion
                {
                    FormId = form.Id,
                    Version = form.Version,
                    StructureJson = form.StructureJson,
                    ChangesDescription = "Initial version",
                    CreatedBy = userId
                };

                _context.FormVersions.Add(formVersion);
                await _context.SaveChangesAsync(); // Второе сохранение - создаем версию

                return form;
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                Console.WriteLine($"### ERROR in CreateFormAsync: {ex.Message}");
                throw;
            }
        }


        //public async Task<bool> UpdateFormAsync(int id, FormUpdateRequest request, int userId)
        //{
        //    var form = await _context.Forms.FindAsync(id);

        //    if (form == null)
        //    {
        //        return false;
        //    }

        //    using var transaction = await _context.Database.BeginTransactionAsync();

        //    try
        //    {
        //        // Create new version
        //        var newVersion = IncrementVersion(form.Version);
        //        var formVersion = new FormVersion
        //        {
        //            FormId = form.Id,
        //            Version = newVersion,
        //            StructureJson = request.StructureJson,
        //            ChangesDescription = request.ChangesDescription,
        //            CreatedBy = userId
        //        };

        //        _context.FormVersions.Add(formVersion);

        //        // Update form
        //        form.Name = request.Name;
        //        form.Description = request.Description;
        //        form.Version = newVersion;
        //        form.StructureJson = request.StructureJson;

        //        await _context.SaveChangesAsync();
        //        await transaction.CommitAsync();

        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}

        public async Task<bool> UpdateFormAsync(int id, FormUpdateRequest request, int userId)
        {
            var form = await _context.Forms.FindAsync(id);

            if (form == null)
            {
                return false;
            }

            try
            {
                // Create new version
                var newVersion = IncrementVersion(form.Version);
                var formVersion = new FormVersion
                {
                    FormId = form.Id,
                    Version = newVersion,
                    StructureJson = request.StructureJson,
                    ChangesDescription = request.ChangesDescription,
                    CreatedBy = userId
                };

                _context.FormVersions.Add(formVersion);

                // Update form
                form.Name = request.Name;
                form.Description = request.Description;
                form.Version = newVersion;
                form.StructureJson = request.StructureJson;

                await _context.SaveChangesAsync(); // Сохраняем все изменения сразу

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"### ERROR in UpdateFormAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteFormAsync(int id)
        {
            var form = await _context.Forms.FindAsync(id);
            
            if (form == null)
            {
                return false;
            }
            
            // Soft delete
            form.IsActive = false;
            await _context.SaveChangesAsync();
            
            return true;
        }
        
        public async Task<IEnumerable<FormVersion>> GetFormVersionsAsync(int formId)
        {
            return await _context.FormVersions
                .Where(v => v.FormId == formId)
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();
        }

        public async Task<FormVersion?> GetFormVersionAsync(int formId, string version)
        {
            return await _context.FormVersions
                .FirstOrDefaultAsync(v => v.FormId == formId && v.Version == version);
        }

        private string IncrementVersion(string currentVersion)
        {
            var versionParts = currentVersion.Split('.');
            if (versionParts.Length == 2 && 
                int.TryParse(versionParts[1], out int minor))
            {
                return $"{versionParts[0]}.{minor + 1}";
            }
            
            return $"{currentVersion}.1";
        }
    }
}