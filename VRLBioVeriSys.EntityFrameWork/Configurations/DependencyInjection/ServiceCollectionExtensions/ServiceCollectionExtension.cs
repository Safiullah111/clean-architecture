using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VRLBioVeriSys.Domain.Services.JwtServices;
using VRLBioVeriSys.Domain.Services.Roles;
using VRLBioVeriSys.Domain.Services.Users;
using VRLBioVeriSys.EntityFrameWork.Configurations.Base;
using VRLBioVeriSys.EntityFrameWork.Configurations.UnitOfWork;
using VRLBioVeriSys.EntityFrameWork.Identity.JwtServices;
using VRLBioVeriSys.EntityFrameWork.Repositories;
using VRLBioVeriSys.EntityFrameWork.Repositories.Roles;
using VRLBioVeriSys.EntityFrameWork.Repositories.Users;
using VRLBIOVERISYS.Domain.Services.UserRoles;
using VRLBIOVERISYS.EntityFrameWork.Repositories.UserRoles;
using VRLBIOVERISYS.Domain.Services.UserClaims;
using VRLBIOVERISYS.EntityFrameWork.Repositories.UserClaims;
using VRLBIOVERISYS.Domain.Services.RoleClaims;
using VRLBIOVERISYS.EntityFrameWork.Repositories.RoleClaims;
using VRLBIOVERISYS.EntityFrameWork.Identity.JwtServices;
using VRLBIOVERISYS.Domain.Services.BiometricDevices;

namespace VRLBioVeriSys.EntityFrameWork.Configurations.DependencyInjection.ServiceCollectionExtensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddEntityFrameWorkModule(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<VRLBioVeriSysDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsAssembly("VRLBioVeriSys.EntityFrameWork");
                });
            options.ConfigureWarnings(w =>
                w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        });

        // Generic repository for all entities
        services.AddGenericRepositories<VRLBioVeriSysDbContext>(
            typeof(UserLogin),
            typeof(LoginFailure),
            typeof(UserLoginHistory),
            typeof(BiometricDevice)
        );
        // Unit of Work
        services.AddScoped<IUnitOfWork, Base.UnitOfWork>();
        // Register your token service
        services.AddScoped<ITokenService, TokenService>();

        // Specific repositories (optional)
        services.AddScoped<IUserRepository, EfCoreUserRepository>();
        services.AddScoped<IRoleRepository, EfCoreRoleRepository>();
        services.AddScoped<IUserRoleRepository, EfCoreUserRoleRepository>();
        services.AddScoped<IUserClaimRepository, EfCoreUserClaimRepository>();
        services.AddScoped<IRoleClaimRepository, EfCoreRoleClaimRepository>();
        // DbContext provider
        services.AddScoped(typeof(IDbContextProvider<>), typeof(DbContextProvider<>));

        return services;
    }
}