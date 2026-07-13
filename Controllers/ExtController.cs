using KSIA.FormService.DTOs;
using KSIA.FormService.Models;
using KSIA.FormService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KSIA.FormService.Controllers
{
    [ApiController]
    [Route("api/ext")]
    [Authorize]
    public class ExtController : ControllerBase
    {
        private readonly IExternalDataService _externalDataService;
        private readonly ILogger<ExtController> _logger;

        public ExtController(IExternalDataService externalDataService, ILogger<ExtController> logger)
        {
            _externalDataService = externalDataService;
            _logger = logger;
        }

        /// Получить данные формы 7 за указанную дату
        /// </summary>
        /// <param name="date">Дата в формате YYYY-MM-DD</param>
        /// <returns>Данные формы 7</returns>
        [HttpGet("form7")]
        [ProducesResponseType(typeof(ExtForm7ResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetForm7Data([FromQuery] DateTime date)
        {
            try
            {
                if (date == default)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid date",
                        Detail = "Date parameter is required",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var data = await _externalDataService.GetForm7DataAsync(date);

                return Ok(data);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Data not found",
                    Detail = ex.Message,
                    Status = StatusCodes.Status404NotFound
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid operation",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM7 data for date {Date}", date);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        
        /// Получить данные формы 7 за диапазон дат
        /// </summary>
        /// <param name="startDate">Начальная дата</param>
        /// <param name="endDate">Конечная дата</param>
        /// <returns>Список данных формы 7</returns>
        [HttpGet("form7/range")]
        [ProducesResponseType(typeof(IEnumerable<ExtForm7ResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetForm7DataRange([FromQuery] DateTime startDate,[FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate > endDate)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid date range",
                        Detail = "Start date must be less than or equal to end date",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var data = await _externalDataService.GetForm7DataRangeAsync(startDate, endDate);

                // Конвертируем в DTO
                var result = data.Select(d => new ExtForm7ResponseDto
                {
                    Date = d.Dt,
                    DataDate = d.Dt,
                    InternalTransportMass = d.InternalTransportMass,
                    InternalTransportTurnover = d.InternalTransportTurnover,
                    TransitAdamovoRusMass = d.TransitAdamovoRusMass,
                    TransitBrodyRusMass = d.TransitBrodyRusMass,
                    transitAdamovoRusTurnover = d.transitAdamovoRusTurnover,
                    transitBrodyRusTurnover = d.transitBrodyRusTurnover,
                    TotalTransitRusMass = d.TransitAdamovoRusMass + d.TransitBrodyRusMass,
                    TotalTransitOtherTurnover = d.transitAdamovoRusTurnover + d.transitBrodyRusTurnover,
                    TotalMass = d.InternalTransportMass + d.TransitAdamovoRusMass + d.TransitBrodyRusMass,
                    TotalTurnover = d.InternalTransportTurnover + d.transitAdamovoRusTurnover + d.transitBrodyRusTurnover,
                    SourceTable = "[KSAO].[dbo].[_get_12trub_n]",
                    RetrievedAt = DateTime.UtcNow
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM7 data range from {StartDate} to {EndDate}",
                    startDate, endDate);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// Проверить доступность источника данных формы 7
        /// </summary>
        [HttpGet("form7/health")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckForm7Health()
        {
            try
            {
                var tableExists = await _externalDataService.CheckExternalTableExistsAsync();

                return Ok(new
                {
                    Healthy = tableExists,
                    Table = "[KSAO].[dbo].[_get_12trub_n]",
                    CheckedAt = DateTime.UtcNow,
                    Message = tableExists ?
                        "External table is accessible" :
                        "External table not found or inaccessible"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking FORM7 health");

                return Ok(new
                {
                    Healthy = false,
                    Table = "[KSAO].[dbo].[_get_12trub_n]",
                    CheckedAt = DateTime.UtcNow,
                    Message = $"Health check failed: {ex.Message}",
                    Error = ex.Message
                });
            }
        }

            /// Получить список доступных дат с данными
        /// </summary>
        /// <param name="limit">Ограничение количества записей (по умолчанию 100)</param>
        [HttpGet("form7/dates")]
        [ProducesResponseType(typeof(IEnumerable<DateTime>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableDates([FromQuery] int limit = 100)
        {
            try
            {
                if (limit <= 0 || limit > 1000)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid limit",
                        Detail = "Limit must be between 1 and 1000",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var dates = await _externalDataService.GetAvailableDatesAsync(limit);

                return Ok(new
                {
                    Count = dates.Count(),
                    Dates = dates,
                    RetrievedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available dates with limit {Limit}", limit);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }



        // ========== МЕТОДЫ ДЛЯ ФОРМЫ 16 ==========
        /// Получить данные формы 16 за указанную дату
        /// </summary>
        /// <param name="date">Дата в формате YYYY-MM-DD</param>
        /// <returns>Данные формы 16</returns>
        [HttpGet("form16")]
        [ProducesResponseType(typeof(ExtForm16ResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetForm16Data([FromQuery] DateTime date)
        {
            try
            {
                if (date == default)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid date",
                        Detail = "Date parameter is required",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var data = await _externalDataService.GetForm16DataAsync(date);

                return Ok(data);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Data not found",
                    Detail = ex.Message,
                    Status = StatusCodes.Status404NotFound
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid operation",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM16 data for date {Date}", date);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// Получить данные формы 16 за диапазон дат с расчетными показателями
        /// </summary>
        /// <param name="startDate">Начальная дата</param>
        /// <param name="endDate">Конечная дата</param>
        /// <returns>Список данных формы 16 с расчетами</returns>
        [HttpGet("form16/range")]
        [ProducesResponseType(typeof(IEnumerable<ExtForm16RangeResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetForm16DataRange(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate > endDate)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid date range",
                        Detail = "Start date must be less than or equal to end date",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var data = await _externalDataService.GetForm16DataWithCalculationsAsync(startDate, endDate);

                return Ok(new
                {
                    Count = data.Count(),
                    StartDate = startDate,
                    EndDate = endDate,
                    Data = data,
                    RetrievedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM16 data range from {StartDate} to {EndDate}",
                    startDate, endDate);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// Проверить доступность источника данных формы 16
        /// </summary>
        [HttpGet("form16/health")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckForm16Health()
        {
            try
            {
                var tableExists = await _externalDataService.CheckForm16TableExistsAsync();

                return Ok(new
                {
                    Healthy = tableExists,
                    Table = "[KSAO].[dbo].[_get_12trub_p]",
                    CheckedAt = DateTime.UtcNow,
                    Message = tableExists ?
                        "External table is accessible" :
                        "External table not found or inaccessible"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking FORM16 health");

                return Ok(new
                {
                    Healthy = false,
                    Table = "[KSAO].[dbo].[_get_12trub_p]",
                    CheckedAt = DateTime.UtcNow,
                    Message = $"Health check failed: {ex.Message}",
                    Error = ex.Message
                });
            }
        }

        /// Получить список доступных дат с данными формы 16
        /// </summary>
        /// <param name="limit">Ограничение количества записей (по умолчанию 100)</param>
        [HttpGet("form16/dates")]
        [ProducesResponseType(typeof(IEnumerable<DateTime>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetForm16AvailableDates([FromQuery] int limit = 100)
        {
            try
            {
                if (limit <= 0 || limit > 1000)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid limit",
                        Detail = "Limit must be between 1 and 1000",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var dates = await _externalDataService.GetForm16AvailableDatesAsync(limit);

                return Ok(new
                {
                    Count = dates.Count(),
                    Dates = dates,
                    RetrievedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM16 available dates with limit {Limit}", limit);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// Получить комбинированные данные форм 7 и 16 за одну дату
        /// </summary>
        /// <param name="date">Дата</param>
        [HttpGet("combined")]
        [ProducesResponseType(typeof(CombinedFormDataDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCombinedFormsData([FromQuery] DateTime date)
        {
            try
            {
                if (date == default)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid date",
                        Detail = "Date parameter is required",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var data = await _externalDataService.GetCombinedFormsDataAsync(date);

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving combined forms data for date {Date}", date);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        // ========== МЕТОДЫ ДЛЯ ФОРМЫ 22 ==========

        /// <summary>
        /// Получить данные формы 22 за указанную дату
        /// </summary>
        /// <param name="date">Дата в формате YYYY-MM-DD</param>
        /// <returns>Данные формы 22</returns>
        [HttpGet("form22")]
        [ProducesResponseType(typeof(ExtForm22ResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetForm22Data([FromQuery] DateTime date)
        {
            try
            {
                if (date == default)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid date",
                        Detail = "Date parameter is required",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var data = await _externalDataService.GetForm22DataAsync(date);

                // Если данных нет, возвращаем пустой список, а не 404
                if (data.RecordCount == 0)
                {
                    return Ok(new
                    {
                        RequestedDate = date,
                        Records = new List<object>(),
                        SourceTable = "[KSAO].[dbo].[_get_12tek_full]",
                        RetrievedAt = DateTime.UtcNow,
                        RecordCount = 0,
                        Message = "No data found for the specified date"
                    });
                }

                return Ok(data);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid operation",
                    Detail = ex.Message,
                    Status = StatusCodes.Status400BadRequest
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM22 data for date {Date}", date);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Проверить доступность источника данных формы 22
        /// </summary>
        [HttpGet("form22/health")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ExtForm22HealthResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckForm22Health()
        {
            try
            {
                var tableExists = await _externalDataService.CheckForm22TableExistsAsync();

                return Ok(new ExtForm22HealthResponseDto
                {
                    TableExists = tableExists,
                    TableName = "[KSAO].[dbo].[_get_12tek_full]",
                    CheckedAt = DateTime.UtcNow,
                    Status = tableExists ? "Table is accessible" : "Table not found or inaccessible"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking FORM22 health");

                return Ok(new ExtForm22HealthResponseDto
                {
                    TableExists = false,
                    TableName = "[KSAO].[dbo].[_get_12tek_full]",
                    CheckedAt = DateTime.UtcNow,
                    Status = $"Health check failed: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Получить список уникальных дат с данными формы 22
        /// </summary>
        /// <param name="limit">Ограничение количества записей (по умолчанию 100)</param>
        [HttpGet("form22/dates")]
        [ProducesResponseType(typeof(ExtForm22DatesResponseDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetForm22AvailableDates([FromQuery] int limit = 100)
        {
            try
            {
                if (limit <= 0 || limit > 1000)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid limit",
                        Detail = "Limit must be between 1 and 1000",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var dates = await _externalDataService.GetForm22AvailableDatesAsync(limit);
                var datesList = dates.ToList();

                return Ok(new ExtForm22DatesResponseDto
                {
                    Dates = datesList,
                    RetrievedAt = DateTime.UtcNow,
                    Count = datesList.Count,
                    SourceTable = "[KSAO].[dbo].[_get_12tek_full]"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM22 available dates with limit {Limit}", limit);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Получить сырые данные формы 22 (для внутреннего использования)
        /// </summary>
        /// <param name="date">Дата</param>
        [HttpGet("form22/raw")]
        [ProducesResponseType(typeof(IEnumerable<ExtForm22Data>), StatusCodes.Status200OK)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetForm22RawData([FromQuery] DateTime date)
        {
            try
            {
                if (date == default)
                {
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Invalid date",
                        Detail = "Date parameter is required",
                        Status = StatusCodes.Status400BadRequest
                    });
                }

                var data = await _externalDataService.GetForm22DataRawAsync(date);

                return Ok(new
                {
                    RequestedDate = date,
                    Data = data,
                    Count = data.Count(),
                    RetrievedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM22 raw data for date {Date}", date);

                return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
                {
                    Title = "Internal server error",
                    Detail = "An error occurred while processing your request",
                    Status = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Общая проверка здоровья всех внешних таблиц (обновленная версия)
        /// </summary>
        [HttpGet("health/all")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AllFormsHealthDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckAllExternalHealth()
        {
            try
            {
                var healthInfo = await _externalDataService.CheckAllFormsHealthAsync();

                return Ok(healthInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking all external health");

                return Ok(new AllFormsHealthDto
                {
                    Form7 = new FormHealthInfo { TableName = "[KSAO].[dbo].[_get_12trub_n]", Exists = false, Status = "Check failed" },
                    Form16 = new FormHealthInfo { TableName = "[KSAO].[dbo].[_get_12trub_p]", Exists = false, Status = "Check failed" },
                    Form22 = new FormHealthInfo { TableName = "[KSAO].[dbo].[_get_12tek_full]", Exists = false, Status = "Check failed" },
                    CheckedAt = DateTime.UtcNow,
                    AllHealthy = false
                });
            }
        }

    }
}