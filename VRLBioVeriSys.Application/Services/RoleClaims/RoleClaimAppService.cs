using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Common.Expections.BusinessExceptions;
using VRLBioVeriSys.Application.Common.Mapping;
using VRLBioVeriSys.Application.Services.Contract.RoleClaims;
using VRLBioVeriSys.Domain.Shared;
using VRLBIOVERISYS.Domain.Services.RoleClaims;

namespace VRLBioVeriSys.Application.Services.RoleClaims;

public class RoleClaimAppService : IRoleClaimAppService
{
    private readonly IRoleClaimRepository _roleClaimRepository;

    public RoleClaimAppService(IRoleClaimRepository roleClaimRepository)
    {
        _roleClaimRepository = roleClaimRepository;
    }

    public async Task<ApiResponse<List<RoleClaimDto>>> GetClaimsAsync(Guid roleId)
    {
        var claims = await _roleClaimRepository.GetClaimsAsync(roleId);

        if (claims == null)
        {
            throw new RoleAppServicesException(roleId.ToString(), VRLBioVeriSysDomainCode.RoleNotFound);
        }

        var claimDtos = ObjectMapper.Mapper.Map<List<RoleClaimDto>>(claims);

        return ApiResponse<List<RoleClaimDto>>.Ok(claimDtos, VRLBioVeriSysDomainCode.RoleRetrievedSuccessfully);
    }

    public async Task<ApiResponse<bool>> AddClaimAsync(Guid roleId, CreateRoleClaimDto input)
    {
        var claim = ObjectMapper.Mapper.Map<RoleClaim>(input);

        claim.RoleId = roleId;

        var result = await _roleClaimRepository.AddClaimAsync(roleId, claim);

        if (!result)
        {
            throw new RoleAppServicesException(roleId.ToString(), VRLBioVeriSysDomainCode.RoleUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.RoleSuccessfullyUpdated);
    }

    public async Task<ApiResponse<bool>> RemoveClaimAsync(Guid roleId, DeleteRoleClaimDto input)
    {
        var claim = ObjectMapper.Mapper.Map<RoleClaim>(input);

        claim.RoleId = roleId;

        var result = await _roleClaimRepository.RemoveClaimAsync(roleId, claim);

        if (!result)
        {
            throw new RoleAppServicesException(roleId.ToString(), VRLBioVeriSysDomainCode.RoleUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.RoleSuccessfullyUpdated);
    }

    public async Task<ApiResponse<bool>> ReplaceClaimsAsync(Guid roleId, List<UpdateRoleClaimDto> input)
    {
        var claims = ObjectMapper.Mapper.Map<List<RoleClaim>>(input);

        foreach (var claim in claims)
        {
            claim.RoleId = roleId;
        }

        var result = await _roleClaimRepository.ReplaceClaimsAsync(roleId, claims);

        if (!result)
        {
            throw new RoleAppServicesException(roleId.ToString(), VRLBioVeriSysDomainCode.RoleUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.RoleSuccessfullyUpdated);
    }
}

