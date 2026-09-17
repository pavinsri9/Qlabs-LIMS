using Qlabs.API.Data;
using Qlabs.Repositories.Implementation;
using Qlabs.Repositories.Interface;
using Qlabs.Services.Implementation;
using Qlabs.Services.Interface;
using Qlabs.Middleware;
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

builder.Services.AddScoped<IApplicantRepository, ApplicantRepository>();
builder.Services.AddScoped<IApplicantService, ApplicantService>();

builder.Services.AddScoped<ILabLocationRepository, LabLocationRepository>();
builder.Services.AddScoped<ILabLocationService, LabLocationService>();

builder.Services.AddScoped<ITestMethodRepository, TestMethodRepository>();
builder.Services.AddScoped<ITestMethodService, TestMethodService>();

builder.Services.AddHttpClient<IInternalAPIService, InternalAPIService>();


// --- Menu permission feature ---
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IMenuRoleMapRepository, MenuRoleMapRepository>();
builder.Services.AddScoped<IMenuRoleMapService, MenuRoleMapService>();

// --- Dynamic Test Report & Template feature ---
builder.Services.AddScoped<IReportTemplateRepository, ReportTemplateRepository>();
builder.Services.AddScoped<ITemplateService, TemplateService>();
builder.Services.AddScoped<ITestReportRepository, TestReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();

// --- Dashboard Analytics ---
builder.Services.AddScoped<IDashboardService, DashboardService>();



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
        builder.Configuration.GetConnectionString("DefaultConnection")));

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

// Menu-based permission checks run after authentication/authorization (role claim available),
// and before the request reaches a controller action.
app.UseMiddleware<MenuPermissionMiddleware>();

app.MapControllers();

app.Run();