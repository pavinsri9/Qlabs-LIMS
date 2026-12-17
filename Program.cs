using Qlabs.API.Data;
using Qlabs.Repositories.Implementation;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Implementation;
using Qlabs.Services.Interface;
using Qlabs.Middleware;
using Microsoft.AspNetCore.Authorization;
using Qlabs.Authorization.Handlers;
using Qlabs.Authorization.Providers;
using Qlabs.Authorization.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using Testing_Module.Repositories.Implementation;
using Testing_Module.Repositories.Interface;
using Testing_Module.Services.Implementation;
using Testing_Module.Services.Interface;

using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IAuditTargetResolver, AuditTargetResolver>();

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IRoleMappingRepository, RoleMappingRepository>();
builder.Services.AddScoped<IRoleMappingService, RoleMappingService>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICustomerReviewService, CustomerReviewService>();
builder.Services.AddScoped<ICustomerReviewRepository, CustomerReviewRepository>();

builder.Services.AddScoped<ISampleTypeRepository, SampleTypeRepository>();
builder.Services.AddScoped<ISampleTypeService, SampleTypeService>();

builder.Services.AddScoped<ITestRepository, TestRepository>();
builder.Services.AddScoped<ITestService, TestService>();

builder.Services.AddScoped<IWashCareInstructionRepository, WashCareInstructionRepository>();
builder.Services.AddScoped<IWashCareInstructionService, WashCareInstructionService>();

builder.Services.AddScoped<ITestStandardRepository, TestStandardRepository>();
builder.Services.AddScoped<ITestStandardService, TestStandardService>();

builder.Services.AddScoped<ITestRequestRepository, TestRequestRepository>();
builder.Services.AddScoped<ITestRequestService, TestRequestService>();

builder.Services.AddScoped<IColorFastnessRepository, ColorFastnessRepository>();
builder.Services.AddScoped<IColorFastnessService, ColorFastnessService>();

builder.Services.AddScoped<ILevelRepository, LevelRepository>();
builder.Services.AddScoped<ILevelService, LevelService>();

builder.Services.AddScoped<ILabLocationRepository, LabLocationRepository>();
builder.Services.AddScoped<ILabLocationService, LabLocationService>();

builder.Services.AddScoped<ITestMethodRepository, TestMethodRepository>();
builder.Services.AddScoped<ITestMethodService, TestMethodService>();

builder.Services.AddScoped<ITestStageRepository, TestStageRepository>();
builder.Services.AddScoped<ITestStageService, TestStageService>();

builder.Services.AddScoped<IPrintTypeRepository, PrintTypeRepository>();
builder.Services.AddScoped<IPrintTypeService, PrintTypeService>();

builder.Services.AddScoped<IColorClassificationRepository, ColorClassificationRepository>();
builder.Services.AddScoped<IColorClassificationService, ColorClassificationService>();

builder.Services.AddScoped<IDivisionRepository, DivisionRepository>();
builder.Services.AddScoped<IDivisionService, DivisionService>();

builder.Services.AddHttpClient<IInternalAPIService, InternalAPIService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});


// --- Policy-Based RBAC: Repositories & Services ---
builder.Services.AddScoped<IFeatureRepository, FeatureRepository>();
builder.Services.AddScoped<IFeatureService, FeatureService>();
builder.Services.AddScoped<IPermissionTypeRepository, PermissionTypeRepository>();
builder.Services.AddScoped<IPermissionTypeService, PermissionTypeService>();
builder.Services.AddScoped<IRoleFeaturePermissionRepository, RoleFeaturePermissionRepository>();
builder.Services.AddScoped<IRoleFeaturePermissionService, RoleFeaturePermissionService>();

// --- Policy-Based RBAC: Authorization Infrastructure ---
builder.Services.AddScoped<IPermissionChecker, PermissionChecker>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

// --- Dynamic Test Report & Template feature ---
builder.Services.AddScoped<IReportTemplateRepository, ReportTemplateRepository>();
builder.Services.AddScoped<ITemplateService, TemplateService>();
builder.Services.AddScoped<ITestReportRepository, TestReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IRevisionReportService, RevisionReportService>();

// --- Dynamic Sample Details & Field Master ---
builder.Services.AddScoped<ISampleFieldRepository, SampleFieldRepository>();
builder.Services.AddScoped<ISampleFieldService, SampleFieldService>();
builder.Services.AddScoped<ISampleDetailsRepository, SampleDetailsRepository>();
builder.Services.AddScoped<ISampleDetailsService, SampleDetailsService>();

// --- Dashboard Analytics ---
builder.Services.AddScoped<IDashboardService, DashboardService>();

// --- Login History & Session Tracking ---
builder.Services.AddSingleton<PendingBeaconLogoutService>();
builder.Services.AddScoped<ILoginHistoryRepository, LoginHistoryRepository>();
builder.Services.AddScoped<ILoginHistoryService, LoginHistoryService>();



var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? "SuperSecretKeyThatIsAtLeast32BytesLong!");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "Qlabs-api",
        ValidAudience = jwtSettings["Audience"] ?? "Qlabs-api-users",
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.FromMinutes(2)
    };
});

builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "qlabs")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Qlabs API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// if (app.Environment.IsDevelopment())
// {
app.UseSwagger();
app.UseSwaggerUI();
// }

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();