using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VRLBioVeriSys.Application.Common.Mapping;
using VRLBioVeriSys.Application.Contract.Services.Roles;
using VRLBioVeriSys.Application.Contract.Services.Users;
using VRLBioVeriSys.Application.Services.Authentication;
using VRLBioVeriSys.Application.Services.BiometricDevices;
using VRLBioVeriSys.Application.Services.Contract.Authentication;
using VRLBioVeriSys.Application.Services.Contract.BiometricDevices;
using VRLBioVeriSys.Application.Services.Contract.RoleClaims;
using VRLBioVeriSys.Application.Services.Contract.UserClaims;
using VRLBioVeriSys.Application.Services.Contract.UserRoles;
using VRLBioVeriSys.Application.Services.RoleClaims;
using VRLBioVeriSys.Application.Services.Roles;
using VRLBioVeriSys.Application.Services.UserClaims;
using VRLBioVeriSys.Application.Services.UserRoles;
using VRLBioVeriSys.Application.Services.Users;
using VRLBioVeriSys.Application.Services.Users.CurrentUsers;


namespace VRLBioVeriSys.Application.Configurations.DependencyInjection.ServiceCollectionExtensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplicationModule(this IServiceCollection services, IConfiguration configuration
        )
    {
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });
        // Register all validators in this assembly
        services.AddValidatorsFromAssemblyContaining<ApplicationAssemblyMarker>();
        services.AddScoped<IUserAppServices, UserAppService>();
        services.AddScoped<ILoginAppService, LoginAppService>();
        services.AddScoped<IRoleAppService, RoleAppService>();
        services.AddScoped<IUserRoleAppService, UserRoleAppService>();
        services.AddScoped<IUserClaimAppService, UserClaimAppService>();
        services.AddScoped<IRoleClaimAppService, RoleClaimAppService>();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IBiometricDeviceAppService, BiometricDeviceAppService>();



        return services;
    }
}
