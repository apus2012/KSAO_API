using KSIA.FormService.Data;
using KSIA.FormService.Models;
using KSIA.FormService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KSIA.FormService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FormDataController : ControllerBase
    {
        private readonly FormDbContext _context;
        private readonly IFormDataService _formDataService;
        private readonly ILogger<FormDataController> _logger;

        public FormDataController(IFormDataService formDataService, ILogger<FormDataController> logger)
        {
            _formDataService = formDataService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FormData>>> GetFormData([FromQuery] FormDataQueryParameters parameters)
        {
            try
            {
                var formData = await _formDataService.GetFormDataAsync(parameters);
                return Ok(formData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving form data");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FormData>> GetFormData(int id)
        {
            try
            {
                var formData = await _formDataService.GetFormDataAsync(id);
                
                if (formData == null)
                {
                    return NotFound();
                }
                
                return Ok(formData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving form data with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<FormData>> CreateFormData([FromBody] FormDataCreateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetCurrentUserId();
                var formData = await _formDataService.CreateFormDataAsync(request, userId);
                return CreatedAtAction(nameof(GetFormData), new { id = formData.Id }, formData);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating form data");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFormData(int id, [FromBody] FormDataUpdateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetCurrentUserId();
                var result = await _formDataService.UpdateFormDataAsync(id, request, userId);
                
                if (!result)
                {
                    return NotFound();
                }
                
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating form data with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFormData(int id)
        {
            try
            {
                var result = await _formDataService.DeleteFormDataAsync(id);
                
                if (!result)
                {
                    return NotFound();
                }
                
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting form data with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("{id}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] FormDataStatusChangeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetCurrentUserId();
                var result = await _formDataService.ChangeStatusAsync(id, request.Status, userId);
                
                if (!result)
                {
                    return NotFound();
                }
                
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error changing status for form data with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("by-form-date")]
        public async Task<ActionResult<IEnumerable<FormData>>> GetFormDataByFormAndDate([FromQuery] int formId,[FromQuery] string date)
        {
            try
            {
                // Проверяем существование формы
                var formExists = await _context.Forms.AnyAsync(f => f.Id == formId);
                if (!formExists)
                {
                    return NotFound(new { error = $"Form with ID {formId} not found" });
                }

                // Парсим дату
                if (!DateTime.TryParse(date, out DateTime targetDate))
                {
                    return BadRequest(new { error = "Invalid date format. Use YYYY-MM-DD" });
                }

                // Получаем данные за указанную дату
                var formData = await _context.FormData
                    .Where(fd => fd.FormId == formId &&
                                fd.CreatedAt.Date == targetDate.Date)
                    .Include(fd => fd.Form)
                    .OrderByDescending(fd => fd.CreatedAt)
                    .ToListAsync();

                return Ok(formData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting form data by date");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        private int GetCurrentUserId()
        {
            // Extract user ID from claims
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub") ?? 
                             User.Claims.FirstOrDefault(c => c.Type == "userId");
            
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            
            throw new UnauthorizedAccessException("Unable to determine user ID");
        }
    }
}