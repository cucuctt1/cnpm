using StudentAPI.Data;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using StudentAPI.Helpers;
using StudentAPI.Middleware;
using StudentAPI.Models.Entities;
using StudentAPI.Repositories;
using StudentAPI.Repositories.Interfaces;
using StudentAPI.Services;
using StudentAPI.Services.Interfaces;
using dotenv.net;

// builder
DotEnv.Load();
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
DbHandler.ConfigureDatabase(builder.Services);

static string GetEnv(params string[] keys)
{
	foreach (string key in keys)
	{
		string? value = Environment.GetEnvironmentVariable(key);
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
	}

	return string.Empty;
}

static string NormalizeOrigin(string origin)
{
	return origin.Trim().TrimEnd('/');
}

string jwtKey = GetEnv("JWT_KEY") is { Length: > 0 } envJwtKey
	? envJwtKey
	: (builder.Configuration["Jwt:Key"] ?? "dev_only_super_secret_key_change_me_2026");

string jwtIssuer = GetEnv("JWT_ISSUER") is { Length: > 0 } envJwtIssuer
	? envJwtIssuer
	: (builder.Configuration["Jwt:Issuer"] ?? "StudentAPI");

string jwtAudience = GetEnv("JWT_AUDIENCE") is { Length: > 0 } envJwtAudience
	? envJwtAudience
	: (builder.Configuration["Jwt:Audience"] ?? "StudentAPIClients");

string corsOriginsRaw = GetEnv("CORS_ALLOWED_ORIGINS");
string ngrokUrl = GetEnv("NGROK_URL");
bool allowNgrokWildcard = GetEnv("CORS_ALLOW_NGROK_WILDCARD").Equals("true", StringComparison.OrdinalIgnoreCase) ||
						  GetEnv("CORS_ALLOW_NGROK_WILDCARD") == "1";

IEnumerable<string> configuredOrigins = string.IsNullOrWhiteSpace(corsOriginsRaw)
	? ["http://localhost:3000", "http://127.0.0.1:3000", "http://localhost:5173", "http://127.0.0.1:5173"]
	: corsOriginsRaw.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

if (!string.IsNullOrWhiteSpace(ngrokUrl))
{
	configuredOrigins = configuredOrigins.Append(ngrokUrl);
}

HashSet<string> allowedOrigins = configuredOrigins
	.Select(NormalizeOrigin)
	.Where(origin => !string.IsNullOrWhiteSpace(origin))
	.ToHashSet(StringComparer.OrdinalIgnoreCase);

builder.Services.AddCors(options =>
{
	options.AddPolicy("ApiCors", policy =>
	{
		policy
			.SetIsOriginAllowed(origin =>
			{
				string normalized = NormalizeOrigin(origin);
				if (allowedOrigins.Contains(normalized))
				{
					return true;
				}

				if (!allowNgrokWildcard)
				{
					return false;
				}

				if (!Uri.TryCreate(normalized, UriKind.Absolute, out Uri? uri))
				{
					return false;
				}

				return uri.Host.EndsWith(".ngrok-free.app", StringComparison.OrdinalIgnoreCase);
			})
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

builder.Services
	.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = jwtIssuer,
			ValidAudience = jwtAudience,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
		};
	});

builder.Services.AddAuthorization();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IHealthService, HealthService>();
builder.Services.AddScoped<IDebugSeedService, DebugSeedService>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<ILecturerRepository, LecturerRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<JwtHelper>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();


// app 
var app = builder.Build();
await DatabaseAutoSetup.InitializeAsync(app.Services, app.Environment);

string seedOnStartup = GetEnv("SEED_ON_STARTUP");
bool shouldSeed = string.IsNullOrWhiteSpace(seedOnStartup) ||
				  seedOnStartup.Equals("true", StringComparison.OrdinalIgnoreCase) ||
				  seedOnStartup == "1";

if (shouldSeed)
{
	await SeedData.InitializeAsync(app.Services);
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors("ApiCors");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RoleAuthorizationMiddleware>();
app.MapControllers();

string appPortValue = GetEnv("APP_PORT", "PORT");
if (int.TryParse(appPortValue, out int appPort) && appPort > 0)
{
	app.Run($"http://0.0.0.0:{appPort}");
}
else
{
	app.Run();
}