using KSIA.FormService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KSIA.FormService.Models;

namespace KSIA.FormService.Controllers
{
    [ApiController]
    [Route("api/forms/{formId}/fields")]
    [Authorize]
    public class FormFieldsController : ControllerBase
    {
        private readonly IFormFieldService _formFieldService;
        private readonly ILogger<FormFieldsController> _logger;

        public FormFieldsController(IFormFieldService formFieldService, ILogger<FormFieldsController> logger)
        {
            _formFieldService = formFieldService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FormFieldDefinition>>> GetFormFields(int formId)
        {
            try
            {
                var fields = await _formFieldService.GetFormFieldsAsync(formId);
                return Ok(fields);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving fields for form with ID {formId}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{fieldId}")]
        public async Task<ActionResult<FormFieldDefinition>> GetFormField(int formId, int fieldId)
        {
            try
            {
                var field = await _formFieldService.GetFormFieldAsync(fieldId);
                
                if (field == null || field.FormId != formId)
                {
                    return NotFound();
                }
                
                return Ok(field);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving field with ID {fieldId} for form with ID {formId}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<ActionResult<FormFieldDefinition>> CreateFormField(int formId, [FromBody] FormFieldCreateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetCurrentUserId();
                request.FormId = formId;
                var field = await _formFieldService.CreateFormFieldAsync(request, userId);
                return CreatedAtAction(nameof(GetFormField), new { formId, fieldId = field.Id }, field);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating form field");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{fieldId}")]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<IActionResult> UpdateFormField(int formId, int fieldId, [FromBody] FormFieldUpdateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetCurrentUserId();
                var result = await _formFieldService.UpdateFormFieldAsync(fieldId, request, userId);
                
                if (!result)
                {
                    return NotFound();
                }
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating field with ID {fieldId} for form with ID {formId}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{fieldId}")]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<IActionResult> DeleteFormField(int formId, int fieldId)
        {
            try
            {
                var result = await _formFieldService.DeleteFormFieldAsync(fieldId);
                
                if (!result)
                {
                    return NotFound();
                }
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting field with ID {fieldId} for form with ID {formId}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("reorder")]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<IActionResult> ReorderFormFields(int formId, [FromBody] List<int> fieldIds)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetCurrentUserId();
                var result = await _formFieldService.ReorderFormFieldsAsync(formId, fieldIds, userId);
                
                if (!result)
                {
                    return BadRequest("Failed to reorder fields");
                }
                
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error reordering fields for form with ID {formId}");
                return StatusCode(500, "Internal server error");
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