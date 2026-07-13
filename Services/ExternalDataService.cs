using KSIA.FormService.Data;
using KSIA.FormService.DTOs;
using KSIA.FormService.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Data;

namespace KSIA.FormService.Services
{
    public class ExternalDataService : IExternalDataService
    {
        private readonly FormDbContext _context;
        private readonly ILogger<ExternalDataService> _logger;
        private readonly string _connectionString;

        public ExternalDataService(FormDbContext context, IConfiguration configuration, ILogger<ExternalDataService> logger)
        {
            _context = context;
            _logger = logger;
            _connectionString = configuration.GetConnectionString("FormDb")
                ?? throw new InvalidOperationException("Connection string 'FormDb' is not configured.");
        }


        // ========== МЕТОДЫ ДЛЯ ФОРМЫ 16 ==========

        public async Task<ExtForm16ResponseDto> GetForm16DataAsync(DateTime date)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT 
                        [dt],
                        [internalTransportMass],
                        [internalTransportTurnover]
                    FROM [KSAO].[dbo].[_get_12trub_p]
                    WHERE [dt] = @Date
                    ORDER BY [dt] DESC";

                var parameters = new { Date = date.Date };

                var data = await connection.QueryFirstOrDefaultAsync<ExtForm16Data>(query, parameters);

                if (data == null)
                {
                    throw new KeyNotFoundException($"No FORM16 data found for date {date:yyyy-MM-dd}");
                }

                // Вычисляем средние значения (предполагаем 30 дней в месяце для примера)
                var averageMassPerDay = data.InternalTransportMass / 30;
                var averageTurnoverPerDay = data.InternalTransportTurnover / 30;

                return new ExtForm16ResponseDto
                {
                    Date = date,
                    DataDate = data.Dt,
                    InternalTransportMass = data.InternalTransportMass,
                    InternalTransportTurnover = data.InternalTransportTurnover,
                    AverageMassPerDay = averageMassPerDay,
                    AverageTurnoverPerDay = averageTurnoverPerDay,
                    SourceTable = "[KSAO].[dbo].[_get_12trub_p]",
                    RetrievedAt = DateTime.UtcNow
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error while retrieving FORM16 data for date {Date}", date);
                throw new InvalidOperationException($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM16 data for date {Date}", date);
                throw;
            }
        }

        public async Task<IEnumerable<ExtForm16Data>> GetForm16DataRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT 
                        [dt],
                        [internalTransportMass],
                        [internalTransportTurnover]
                    FROM [KSAO].[dbo].[_get_12trub_p]
                    WHERE [dt] BETWEEN @StartDate AND @EndDate
                    ORDER BY [dt] DESC";

                var parameters = new
                {
                    StartDate = startDate.Date,
                    EndDate = endDate.Date
                };

                return await connection.QueryAsync<ExtForm16Data>(query, parameters);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error while retrieving FORM16 data range from {StartDate} to {EndDate}",
                    startDate, endDate);
                throw new InvalidOperationException($"Database error: {ex.Message}");
            }
        }

        public async Task<IEnumerable<ExtForm16RangeResponseDto>> GetForm16DataWithCalculationsAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var data = await GetForm16DataRangeAsync(startDate, endDate);
                var orderedData = data.OrderBy(d => d.Dt).ToList();

                var result = new List<ExtForm16RangeResponseDto>();
                decimal cumulativeMass = 0;
                decimal cumulativeTurnover = 0;

                for (int i = 0; i < orderedData.Count; i++)
                {
                    var current = orderedData[i];
                    cumulativeMass += current.InternalTransportMass;
                    cumulativeTurnover += current.InternalTransportTurnover;

                    decimal dailyGrowthMass = 0;
                    decimal dailyGrowthTurnover = 0;

                    if (i > 0)
                    {
                        var previous = orderedData[i - 1];
                        dailyGrowthMass = current.InternalTransportMass - previous.InternalTransportMass;
                        dailyGrowthTurnover = current.InternalTransportTurnover - previous.InternalTransportTurnover;
                    }

                    result.Add(new ExtForm16RangeResponseDto
                    {
                        Date = current.Dt,
                        InternalTransportMass = current.InternalTransportMass,
                        InternalTransportTurnover = current.InternalTransportTurnover,
                        CumulativeMass = cumulativeMass,
                        CumulativeTurnover = cumulativeTurnover,
                        DailyGrowthMass = dailyGrowthMass,
                        DailyGrowthTurnover = dailyGrowthTurnover
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating FORM16 data with calculations from {StartDate} to {EndDate}",
                    startDate, endDate);
                throw;
            }
        }

        public async Task<bool> CheckForm16TableExistsAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT CASE 
                        WHEN EXISTS (
                            SELECT 1 
                            FROM INFORMATION_SCHEMA.TABLES 
                            WHERE TABLE_SCHEMA = 'dbo' 
                            AND TABLE_NAME = '_get_12trub_p'
                            AND TABLE_CATALOG = 'KSAO'
                        ) THEN 1 
                        ELSE 0 
                    END";

                var result = await connection.ExecuteScalarAsync<int>(query);
                return result == 1;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to check FORM16 table existence");
                return false;
            }
        }

        public async Task<IEnumerable<DateTime>> GetForm16AvailableDatesAsync(int limit = 100)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT TOP (@Limit) [dt]
                    FROM [KSAO].[dbo].[_get_12trub_p]
                    ORDER BY [dt] DESC";

                var parameters = new { Limit = limit };

                return await connection.QueryAsync<DateTime>(query, parameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM16 available dates");
                throw;
            }
        }

        public async Task<CombinedFormDataDto> GetCombinedFormsDataAsync(DateTime date)
        {
            try
            {
                ExtForm7ResponseDto? form7Data = null;
                ExtForm16ResponseDto? form16Data = null;

                // Пытаемся получить данные формы 7
                try
                {
                    form7Data = await GetForm7DataAsync(date);
                }
                catch (KeyNotFoundException)
                {
                    _logger.LogWarning("FORM7 data not found for date {Date}", date);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving FORM7 data for combined request");
                }

                // Пытаемся получить данные формы 16
                try
                {
                    form16Data = await GetForm16DataAsync(date);
                }
                catch (KeyNotFoundException)
                {
                    _logger.LogWarning("FORM16 data not found for date {Date}", date);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving FORM16 data for combined request");
                }

                // Вычисляем общие итоги
                decimal totalMass = (form7Data?.TotalMass ?? 0) + (form16Data?.InternalTransportMass ?? 0);
                decimal totalTurnover = (form7Data?.TotalTurnover ?? 0) + (form16Data?.InternalTransportTurnover ?? 0);

                return new CombinedFormDataDto
                {
                    Date = date,
                    Form7Data = form7Data,
                    Form16Data = form16Data,
                    Summary = new CombinedSummary
                    {
                        TotalMassBothForms = totalMass,
                        TotalTurnoverBothForms = totalTurnover,
                        IsComplete = form7Data != null && form16Data != null
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting combined forms data for date {Date}", date);
                throw;
            }
        }

        public async Task<ExtForm7ResponseDto> GetForm7DataAsync(DateTime date)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT 
                        [dt],
                        [internalTransportMass],
                        [internalTransportTurnover],
                        [transitAdamovoRusMass],
                        [transitBrodyRusMass],
                        [transitAdamovoRusTurnover],
                        [transitBrodyRusTurnover]
                    FROM [KSAO].[dbo].[_get_12trub_n]
                    WHERE [dt] = @Date
                    ORDER BY [dt] DESC";

                var parameters = new { Date = date.Date };

                var data = await connection.QueryFirstOrDefaultAsync<ExtForm7Data>(query, parameters);

                if (data == null)
                {
                    throw new KeyNotFoundException($"No data found for date {date:yyyy-MM-dd}");
                }

                // Вычисляем итоговые значения
                var totalTransitRusMass = data.TransitAdamovoRusMass + data.TransitBrodyRusMass;
                var totalTransitOtherTurnover = data.transitAdamovoRusTurnover + data.transitBrodyRusTurnover;
                var totalMass = data.InternalTransportMass + totalTransitRusMass;
                var totalTurnover = data.InternalTransportTurnover + totalTransitOtherTurnover;

                return new ExtForm7ResponseDto
                {
                    Date = date,
                    DataDate = data.Dt,
                    InternalTransportMass = data.InternalTransportMass,
                    InternalTransportTurnover = data.InternalTransportTurnover,
                    TransitAdamovoRusMass = data.TransitAdamovoRusMass,
                    TransitBrodyRusMass = data.TransitBrodyRusMass,
                    transitAdamovoRusTurnover = data.transitAdamovoRusTurnover,
                    transitBrodyRusTurnover = data.transitBrodyRusTurnover,
                    TotalTransitRusMass = totalTransitRusMass,
                    TotalTransitOtherTurnover = totalTransitOtherTurnover,
                    TotalMass = totalMass,
                    TotalTurnover = totalTurnover,
                    SourceTable = "[KSAO].[dbo].[_get_12trub_n]",
                    RetrievedAt = DateTime.UtcNow
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error while retrieving FORM7 data for date {Date}", date);
                throw new InvalidOperationException($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM7 data for date {Date}", date);
                throw;
            }
        }

        public async Task<IEnumerable<ExtForm7Data>> GetForm7DataRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT 
                        [dt],
                        [internalTransportMass],
                        [internalTransportTurnover],
                        [transitAdamovoRusMass],
                        [transitBrodyRusMass],
                        [transitAdamovoRusTurnover],
                        [transitBrodyRusTurnover]
                    FROM [KSAO].[dbo].[_get_12trub_n]
                    WHERE [dt] BETWEEN @StartDate AND @EndDate
                    ORDER BY [dt] DESC";

                var parameters = new
                {
                    StartDate = startDate.Date,
                    EndDate = endDate.Date
                };

                return await connection.QueryAsync<ExtForm7Data>(query, parameters);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error while retrieving FORM7 data range from {StartDate} to {EndDate}",
                    startDate, endDate);
                throw new InvalidOperationException($"Database error: {ex.Message}");
            }
        }

        public async Task<bool> CheckExternalTableExistsAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT CASE 
                        WHEN EXISTS (
                            SELECT 1 
                            FROM INFORMATION_SCHEMA.TABLES 
                            WHERE TABLE_SCHEMA = 'dbo' 
                            AND TABLE_NAME = '_get_12trub_n'
                            AND TABLE_CATALOG = 'KSAO'
                        ) THEN 1 
                        ELSE 0 
                    END";

                var result = await connection.ExecuteScalarAsync<int>(query);
                return result == 1;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to check external table existence");
                return false;
            }
        }

        public async Task<IEnumerable<DateTime>> GetAvailableDatesAsync(int limit = 100)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT TOP (@Limit) [dt]
                    FROM [KSAO].[dbo].[_get_12trub_n]
                    ORDER BY [dt] DESC";

                var parameters = new { Limit = limit };

                return await connection.QueryAsync<DateTime>(query, parameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available dates");
                throw;
            }
        }


        // ========== МЕТОДЫ ДЛЯ ФОРМЫ 22 ==========

        public async Task<ExtForm22ResponseDto> GetForm22DataAsync(DateTime date)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
            SELECT 
                [curr_id],
                [curr_dt],
                -- Преобразуем поля в правильные типы
                CAST([curr_year] AS NVARCHAR(10)) as CurrYear,
                CAST([curr_month] AS NVARCHAR(10)) as CurrMonth,
                [GroupCode],
                CAST([curr_c1] AS NVARCHAR(50)) as CurrC1,
                CAST([curr_c2] AS NVARCHAR(50)) as CurrC2,
                CAST([curr_c3] AS NVARCHAR(50)) as CurrC3,
                CAST([curr_c4] AS NVARCHAR(50)) as CurrC4,
                CAST([curr_c5] AS NVARCHAR(50)) as CurrC5,
                CAST([prev_c1] AS NVARCHAR(50)) as PrevC1,
                CAST([prev_c2] AS NVARCHAR(50)) as PrevC2,
                CAST([prev_c3] AS NVARCHAR(50)) as PrevC3,
                CAST([prev_c4] AS NVARCHAR(50)) as PrevC4,
                CAST([prev_c5] AS NVARCHAR(50)) as PrevC5
            FROM [KSAO].[dbo].[_get_12tek_full]
            WHERE CONVERT(date, [curr_dt]) = CONVERT(date, @Date)
            ORDER BY [curr_id]";

                var parameters = new { Date = date };

                   var data = await connection.QueryAsync<ExtForm22Data>(query, parameters);

                var records = data.Select(d => new ExtForm22RecordDto
                {
                    CurrId = d.CurrId,
                    CurrDt = d.CurrDt,
                    CurrYear = d.CurrYear,
                    CurrMonth = d.CurrMonth,
                    GroupCode = d.GroupCode,
                    CurrC1 = d.CurrC1,
                    CurrC2 = d.CurrC2,
                    CurrC3 = d.CurrC3,
                    CurrC4 = d.CurrC4,
                    CurrC5 = d.CurrC5,
                    PrevC1 = d.PrevC1,
                    PrevC2 = d.PrevC2,
                    PrevC3 = d.PrevC3,
                    PrevC4 = d.PrevC4,
                    PrevC5 = d.PrevC5
                }).ToList();

                return new ExtForm22ResponseDto
                {
                    RequestedDate = date,
                    Records = records,
                    SourceTable = "[KSAO].[dbo].[_get_12tek_full]",
                    RetrievedAt = DateTime.UtcNow,
                    RecordCount = records.Count
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error while retrieving FORM22 data for date {Date}", date);
                throw new InvalidOperationException($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM22 data for date {Date}", date);
                throw;
            }
        }

        public async Task<IEnumerable<ExtForm22Data>> GetForm22DataRawAsync(DateTime date)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
            SELECT 
                [curr_id],
                [curr_dt],
                [curr_year],
                [curr_month],
                [GroupCode],
                [curr_c1],
                [curr_c2],
                [curr_c3],
                [curr_c4],
                [curr_c5],
                [prev_c1],
                [prev_c2],
                [prev_c3],
                [prev_c4],
                [prev_c5]
            FROM [KSAO].[dbo].[_get_12tek_full]
            WHERE CONVERT(date, [curr_dt]) = CONVERT(date, @Date)
            ORDER BY [curr_id]";

                var parameters = new { Date = date };

                return await connection.QueryAsync<ExtForm22Data>(query, parameters);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error while retrieving FORM22 raw data for date {Date}", date);
                throw new InvalidOperationException($"Database error: {ex.Message}");
            }
        }

        public async Task<bool> CheckForm22TableExistsAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
            SELECT CASE 
                WHEN EXISTS (
                    SELECT 1 
                    FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_SCHEMA = 'dbo' 
                    AND TABLE_NAME = '_get_12tek_full'
                    AND TABLE_CATALOG = 'KSAO'
                ) THEN 1 
                ELSE 0 
            END";

                var result = await connection.ExecuteScalarAsync<int>(query);
                return result == 1;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to check FORM22 table existence");
                return false;
            }
        }

        public async Task<IEnumerable<DateTime>> GetForm22AvailableDatesAsync(int limit = 100)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"
            SELECT DISTINCT TOP (@Limit) [curr_dt]
            FROM [KSAO].[dbo].[_get_12tek_full]
            ORDER BY [curr_dt] DESC";

                var parameters = new { Limit = limit };

                return await connection.QueryAsync<DateTime>(query, parameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving FORM22 available dates");
                throw;
            }
        }

        public async Task<AllFormsHealthDto> CheckAllFormsHealthAsync()
        {
            var form7Exists = await CheckExternalTableExistsAsync();
            var form16Exists = await CheckForm16TableExistsAsync();
            var form22Exists = await CheckForm22TableExistsAsync();

            return new AllFormsHealthDto
            {
                Form7 = new FormHealthInfo
                {
                    TableName = "[KSAO].[dbo].[_get_12trub_n]",
                    Exists = form7Exists,
                    Status = form7Exists ? "OK" : "Table not found"
                },
                Form16 = new FormHealthInfo
                {
                    TableName = "[KSAO].[dbo].[_get_12trub_p]",
                    Exists = form16Exists,
                    Status = form16Exists ? "OK" : "Table not found"
                },
                Form22 = new FormHealthInfo
                {
                    TableName = "[KSAO].[dbo].[_get_12tek_full]",
                    Exists = form22Exists,
                    Status = form22Exists ? "OK" : "Table not found"
                },
                CheckedAt = DateTime.UtcNow,
                AllHealthy = form7Exists && form16Exists && form22Exists
            };
        }
    }
}