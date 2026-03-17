using VRLBioVeriSys.Application.Common;
using VRLBioVeriSys.Application.Contract.Localization;
using VRLBioVeriSys.Application.Configurations.DependencyInjection.ServiceCollectionExtensions;
using VRLBioVeriSys.Controllers.DependencyInjection.ServiceCollectionExtensions;
using VRLBioVeriSys.EntityFrameWork.Configurations;
using VRLBioVeriSys.EntityFrameWork.Configurations.DependencyInjection.ServiceCollectionExtensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "VRLBioVeriSys API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Token like: Bearer {your token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
builder.Services.AddDbContext<VRLBioVeriSysDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.MigrationsAssembly("VRLBioVeriSys.EntityFrameWork")
    ));
builder.Services.AddLogging();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console() // Optional: still log to console
    .WriteTo.File("Logs/log-.txt", // Log file path (auto-creates folder)
        rollingInterval: RollingInterval.Day, // Creates new file each day
        retainedFileCountLimit: 7, // Keep last 7 days of logs
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddHttpContextAccessor();
builder.Services.AddEntityFrameWorkModule(builder.Configuration);
builder.Services.AddApplicationModule(builder.Configuration);
builder.Services.AddControllerModule(builder.Configuration);

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "VRLBioVeriSys v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication(); // authenticate first
app.UseAuthorization(); // then authorize

ApplicationGlobalConfigurator.ConfigureGlobals(app.Services);

app.Use(async (context, next) =>
{
    var langHeader = context.Request.Headers["Accept-Language"].FirstOrDefault();
    var langCode = "en";

    if (!string.IsNullOrEmpty(langHeader))
    {
        var primary = langHeader.Split(',')[0]; // en-US
        langCode = primary.Split('-')[0]; // en
    }

    L.SetCulture(langCode);

    await next();
});

app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.Run();
Log.CloseAndFlush();