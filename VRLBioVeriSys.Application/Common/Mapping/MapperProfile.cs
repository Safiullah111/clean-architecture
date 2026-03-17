using AutoMapper;
using VRLBioVeriSys.Application.Contract.Services.Roles;
using VRLBioVeriSys.Application.Contract.Services.Users;
using VRLBioVeriSys.Application.Services.Contract.JwtServices;
using VRLBioVeriSys.Application.Services.Contract.UserClaims;
using VRLBioVeriSys.Application.Services.Contract.RoleClaims;
using VRLBioVeriSys.Domain.Services.JwtServices;
using VRLBioVeriSys.Domain.Services.Roles;
using VRLBioVeriSys.Domain.Services.Users;
using VRLBIOVERISYS.Domain.Services.UserClaims;
using VRLBIOVERISYS.Domain.Services.RoleClaims;

namespace VRLBioVeriSys.Application.Common.Mapping
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>();
            CreateMap<Role, RoleDto>();
            CreateMap<JwtToken, JwtTokenDto>();

            CreateMap<UserClaim, UserClaimDto>();
            CreateMap<CreateUserClaimDto, UserClaim>();
            CreateMap<UpdateUserClaimDto, UserClaim>();
            CreateMap<DeleteUserClaimDto, UserClaim>();

            CreateMap<RoleClaim, RoleClaimDto>();
            CreateMap<CreateRoleClaimDto, RoleClaim>();
            CreateMap<UpdateRoleClaimDto, RoleClaim>();
            CreateMap<DeleteRoleClaimDto, RoleClaim>();
        }
    }
}

