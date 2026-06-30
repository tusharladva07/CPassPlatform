using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;
using System.Text.Json.Serialization;
using TenantPaasSSystem.Api.Middleware;
using TenantPaaSSystem.Application.Configurations;
using TenantPaaSSystem.Application.Constants;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Application.Interfaces.Encryption;
using TenantPaaSSystem.Application.Interfaces.Providers;
using TenantPaaSSystem.Application.Validators;
using TenantPaaSSystem.Infrastructure.BackgroundServices;
using TenantPaaSSystem.Infrastructure.Persistence;
using TenantPaaSSystem.Infrastructure.Providers;
using TenantPaaSSystem.Infrastructure.Services;
using TenantPaaSSystem.Infrastructure.Services.Encryption;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions
            .Converters
            .Add(
                new JsonStringEnumConverter()
            );
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "Tenant PaaS API",
            Version = "v1"
        });

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description =
                "Enter JWT token without 'Bearer ' prefix"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference =
                        new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });
});

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IApiKeyService, ApiKeyService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMessageService,MessageService>();
builder.Services.AddScoped<IDashboardService,DashboardService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IProviderService, ProviderService>();
builder.Services.AddScoped<SmtpEmailProvider>();
builder.Services.AddSingleton<IMessageQueue,MessageQueue>();
builder.Services.AddScoped<TwilioSmsProvider>();
builder.Services.AddScoped<IProviderFactory,ProviderFactory>();
builder.Services.AddScoped<IProviderResolver, ProviderResolver>();
builder.Services.AddScoped<ITenantManagementService,TenantManagementService>();
builder.Services.AddScoped<IContactService,ContactService>();
builder.Services.AddScoped<ITemplateService,TemplateService>();
builder.Services.AddScoped<ICampaignService,CampaignService>();
builder.Services.AddScoped<IEncryptionService,EncryptionService>();
builder.Services.AddScoped<IContactListService,ContactListService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHostedService<MessageProcessorService>();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AngularCorsPolicy",
        policy =>
        {
            policy
                .WithOrigins(
                    "http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/log-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Services.AddSingleton<JwtOptions>(sp => builder.Configuration.GetSection("Jwt").Get<JwtOptions>());
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtOptions>();
var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(option =>
    {
        option.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,

            IssuerSigningKey =
                    new SymmetricSecurityKey(key)
        };
    });
builder.Host.UseSerilog();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        "SuperAdminOnly",
        policy =>
            policy.RequireRole(SystemRoles.SuperAdmin));

    options.AddPolicy(
        "TenantAdminOnly",
        policy =>
            policy.RequireRole(SystemRoles.TenantAdmin));

    options.AddPolicy(
        "DeveloperOnly",
        policy =>
            policy.RequireRole(SystemRoles.Developer));

    options.AddPolicy(
        "AdminOnly",
        policy =>
            policy.RequireRole(
                SystemRoles.SuperAdmin,
                SystemRoles.TenantAdmin));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AngularCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    await DbSeeder.SeedAsync(dbContext);
}

app.Run();
