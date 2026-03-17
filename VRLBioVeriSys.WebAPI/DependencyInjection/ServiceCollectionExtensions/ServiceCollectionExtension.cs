using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VRLBioVeriSys.Domain.Services.JwtServices;
using VRLBioVeriSys.Domain.Shared.Enums;
using VRLBioVeriSys.EntityFrameWork.Configurations;
using VRLBioVeriSys.EntityFrameWork.Identity;
using VRLBioVeriSys.Presentation.MiddleWare;

namespace VRLBioVeriSys.Controllers.DependencyInjection.ServiceCollectionExtensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddControllerModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IExceptionStatusCodeMapper, ExceptionStatusCodeMapper>();
        services.Configure<JwtSettings>(configuration.GetSection("JwtSetting"));
        var jwtSettings = configuration.GetSection("JwtSetting").Get<JwtSettings>();

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireDigit = true;
            options.User.RequireUniqueEmail = true;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
        })
           .AddEntityFrameworkStores<VRLBioVeriSysDbContext>()
           .AddDefaultTokenProviders();
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(
                JwtBearerDefaults.AuthenticationScheme,
                option =>
                {
                    option.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.Key)),
                        ClockSkew = TimeSpan.Zero
                    };
                });


        services.AddAuthorization(options =>
        {
            options.AddPolicy(UserRole.Admin.ToString(), policy => policy.RequireRole("Admin"));
            options.AddPolicy(UserRole.User.ToString(), policy => policy.RequireRole("User"));
            options.AddPolicy(UserRole.Guest.ToString(), policy => policy.RequireRole("User"));
        });
        services.Configure<JwtSettings>(
     configuration.GetSection("JwtSetting"));
        return services;
    }
}