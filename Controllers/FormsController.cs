using KSIA.FormService.Models;
using KSIA.FormService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace KSIA.FormService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FormsController : ControllerBase
    {
        private readonly IFormService _formService;
        private readonly ILogger<FormsController> _logger;

        public FormsController(IFormService formService, ILogger<FormsController> logger)
        {
            _formService = formService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Form>>> GetForms([FromQuery] FormQueryParameters parameters)
        {
            try
            {
                var forms = await _formService.GetFormsAsync(parameters);
                return Ok(forms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving forms");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Form>> GetForm(int id)
        {
            try
            {
                var form = await _formService.GetFormAsync(id);
                
                if (form == null)
                {
                    return NotFound();
                }
                
                return Ok(form);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving form with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<ActionResult<Form>> CreateForm([FromBody] FormCreateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetCurrentUserId();
                var form = await _formService.CreateFormAsync(request, userId);
                return CreatedAtAction(nameof(GetForm), new { id = form.Id }, form);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating form");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<IActionResult> UpdateForm(int id, [FromBody] FormUpdateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = GetCurrentUserId();
                var result = await _formService.UpdateFormAsync(id, request, userId);
                
                if (!result)
                {
                    return NotFound();
                }
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating form with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteForm(int id)
        {
            try
            {
                var result = await _formService.DeleteFormAsync(id);
                
                if (!result)
                {
                    return NotFound();
                }
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting form with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}/versions")]
        public async Task<ActionResult<IEnumerable<FormVersion>>> GetFormVersions(int id)
        {
            try
            {
                var versions = await _formService.GetFormVersionsAsync(id);
                return Ok(versions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving versions for form with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}/versions/{version}")]
        public async Task<ActionResult<FormVersion>> GetFormVersion(int id, string version)
        {
            try
            {
                var formVersion = await _formService.GetFormVersionAsync(id, version);
                
                if (formVersion == null)
                {
                    return NotFound();
                }
                
                return Ok(formVersion);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving version {version} for form with ID {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        //private int GetCurrentUserId()
        //{
        // Extract user ID from claims
        //    var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub") ?? 
        //                     User.Claims.FirstOrDefault(c => c.Type == "userId");
        //    
        //    if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
        //    {
        //        return userId;
        //    }
        //    
        //    throw new UnauthorizedAccessException("Unable to determine user ID");
        //}

        private int GetCurrentUserId()
        {
            try
            {
                Console.WriteLine("### Available claims:");
                foreach (var claim in User.Claims)
                {
                    Console.WriteLine($"### {claim.Type} = {claim.Value}");
                }

                // Попробуем разные варианты claim'ов
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub") ??
                                 User.Claims.FirstOrDefault(c => c.Type == "userId") ??
                                 User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier) ??
                                 User.Claims.FirstOrDefault(c => c.Type == "nameid");

                if (userIdClaim != null)
                {
                    Console.WriteLine($"### Found user ID claim: {userIdClaim.Type} = {userIdClaim.Value}");

                    if (int.TryParse(userIdClaim.Value, out int userId))
                    {
                        return userId;
                    }
                    else
                    {
                        // Если ID не число, используем хэш
                        return Math.Abs(userIdClaim.Value.GetHashCode());
                    }
                }

                // Если не нашли claim, используем дефолтное значение для тестирования
                Console.WriteLine("### No user ID claim found, using default ID 1");
                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"### Error getting user ID: {ex.Message}");
                return 1; // Дефолтное значение для тестирования
            }
        }
    }
}