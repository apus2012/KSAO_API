using KSIA.FormService.Data;
using KSIA.FormService.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles; // Игнорировать циклы
        options.JsonSerializerOptions.MaxDepth = 64; // Увеличить глубину
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { 
        Title = "KSIA Form Service API", 
        Version = "v1",
        Description = "API для управления формами отчетности в корпоративной системе агрегации отчетности",
        Contact = new OpenApiContact
        {
            Name = "ASUP",
            Email = "asup@transoil.by"
        }
    });
    
    // Добавляем поддержку JWT в Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Add DbContext with SQL Server
var connectionString = builder.Configuration.GetConnectionString("FormDb");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'FormDb' is not configured.");
}

builder.Services.AddDbContext<FormDbContext>(options =>
{
    options.UseSqlServer(connectionString,
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
            sqlOptions.CommandTimeout(60);
            sqlOptions.MigrationsAssembly("KSIA.FormService");
        });
});

// Add services
builder.Services.AddScoped<IFormService, FormService>();
builder.Services.AddScoped<IFormDataService, FormDataService>();
builder.Services.AddScoped<IFormFieldService, FormFieldService>();
builder.Services.AddScoped<IExternalDataService, ExternalDataService>();

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck("sqlserver-check", new SqlConnectionHealthCheck(connectionString), HealthStatus.Unhealthy, new[] { "ready" })
    .AddDbContextCheck<FormDbContext>("dbcontext-check")
    .AddCheck<ExternalDataHealthCheck>("external-table-check", HealthStatus.Degraded, new[] { "ready" });

// Add authentication
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.Authority = builder.Configuration["Auth:Authority"];
//        options.Audience = builder.Configuration["Auth:Audience"];
//        options.RequireHttpsMetadata = false; // Для разработки, в production должно быть true
//    });

// Add authentication with detailed configuration
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Auth:Issuer"] ?? "KSIA",
            ValidAudience = builder.Configuration["Auth:Audience"] ?? "ksia-form-service",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Auth:SecretKey"] ?? "your-super-secret-key-with-at-least-32-characters")),
            ClockSkew = TimeSpan.Zero // Убираем задержку для тестирования
        };

        // Добавляем детальное логирование
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"### AUTH FAILED: {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine("### TOKEN VALIDATED SUCCESSFULLY");
                Console.WriteLine($"### User: {context.Principal?.Identity?.Name}");
                Console.WriteLine($"### Roles: {string.Join(", ", context.Principal?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? Array.Empty<string>())}");
                return Task.CompletedTask;
            },
            OnMessageReceived = context =>
            {
                Console.WriteLine($"### TOKEN RECEIVED: {context.Token?.Substring(0, Math.Min(20, context.Token?.Length ?? 0))}...");
                return Task.CompletedTask;
            }
        };
    });

// Add authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("Editor", policy => policy.RequireRole("Editor", "Admin"));
    options.AddPolicy("Viewer", policy => policy.RequireRole("Viewer", "Editor", "Admin"));
});

// Add CORS
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", policy =>
//    {
//        policy.AllowAnyOrigin()
//              .AllowAnyMethod()
//              .AllowAnyHeader();
//    });
//});

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // React dev server
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "KSIA Form Service API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

// Use CORS
app.UseCors("ReactApp");

app.UseAuthentication();
app.UseAuthorization();

// Add health check endpoint
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = (check) => check.Tags.Contains("ready"),
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                exception = entry.Value.Exception?.Message,
                duration = entry.Value.Duration.ToString()
            }),
            timestamp = DateTime.UtcNow
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = (_) => false
});

app.MapControllers();

// Initialize database with retry logic
var retryCount = 0;
var maxRetryCount = 5;
var retryDelay = TimeSpan.FromSeconds(10);

while (retryCount < maxRetryCount)
{
    try
    {
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<FormDbContext>();
            
            // Применяем миграции
            dbContext.Database.Migrate();
            
            // Проверяем подключение
            var canConnect = dbContext.Database.CanConnect();
            if (!canConnect)
            {
                throw new Exception("Cannot connect to database after migration");
            }
            
            Console.WriteLine("Database migrated successfully");
        }
        break;
    }
    catch (SqlException ex) when (ex.Number == 53 || ex.Number == -2 || ex.Number == 4060)
    {
        // Network-related error or login failed, retry
        retryCount++;
        Console.WriteLine($"Database connection failed (attempt {retryCount}/{maxRetryCount}). Error: {ex.Message}. Retrying in {retryDelay.TotalSeconds} seconds...");
        await Task.Delay(retryDelay);
        
        if (retryCount == maxRetryCount)
        {
            Console.WriteLine("Failed to connect to database after multiple attempts. Application will start without database initialization.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database initialization failed: {ex.Message}");
        break;
    }
}

app.Run();

// Реализация кастомной проверки здоровья для SQL Server

// Добавьте класс для health check:
// Обновленный ExternalDataHealthCheck для обеих таблиц
public class ExternalDataHealthCheck : IHealthCheck
{
    private readonly IServiceProvider _serviceProvider;

    public ExternalDataHealthCheck(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var externalDataService = scope.ServiceProvider.GetRequiredService<IExternalDataService>();

            var form7Exists = await externalDataService.CheckExternalTableExistsAsync();
            var form16Exists = await externalDataService.CheckForm16TableExistsAsync();

            var status = form7Exists && form16Exists
                ? HealthStatus.Healthy
                : (form7Exists || form16Exists ? HealthStatus.Degraded : HealthStatus.Unhealthy);

            var description = new List<string>();
            if (form7Exists) description.Add("FORM7 table accessible");
            else description.Add("FORM7 table missing");

            if (form16Exists) description.Add("FORM16 table accessible");
            else description.Add("FORM16 table missing");

            return new HealthCheckResult(
                status,
                string.Join("; ", description),
                data: new Dictionary<string, object>
                {
                    ["form7_table"] = form7Exists,
                    ["form16_table"] = form16Exists,
                    ["checked_at"] = DateTime.UtcNow
                });
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Error checking external tables", ex);
        }
    }
}
public class SqlConnectionHealthCheck : IHealthCheck
{
    private readonly string _connectionString;

    public SqlConnectionHealthCheck(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1";
            await command.ExecuteScalarAsync(cancellationToken);
            
            return HealthCheckResult.Healthy("SQL Server connection is OK");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("SQL Server connection failed", ex);
        }
    }
}