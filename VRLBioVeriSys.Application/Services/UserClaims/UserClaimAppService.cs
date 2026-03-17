using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Common.Expections;
using VRLBioVeriSys.Application.Common.Mapping;
using VRLBioVeriSys.Application.Services.Contract.UserClaims;
using VRLBioVeriSys.Domain.Shared;
using VRLBIOVERISYS.Domain.Services.UserClaims;

namespace VRLBioVeriSys.Application.Services.UserClaims;

public class UserClaimAppService : IUserClaimAppService
{
    private readonly IUserClaimRepository _userClaimRepository;

    public UserClaimAppService(IUserClaimRepository userClaimRepository)
    {
        _userClaimRepository = userClaimRepository;
    }

    public async Task<ApiResponse<List<UserClaimDto>>> GetClaimsAsync(Guid userId)
    {
        var claims = await _userClaimRepository.GetClaimsAsync(userId);

        if (claims == null)
        {
            throw new UserException(userId.ToString(), VRLBioVeriSysDomainCode.UserNotFound);
        }

        var claimDtos = ObjectMapper.Mapper.Map<List<UserClaimDto>>(claims);

        return ApiResponse<List<UserClaimDto>>.Ok(claimDtos, VRLBioVeriSysDomainCode.UserRetrievedSuccessfully);
    }

    public async Task<ApiResponse<bool>> AddClaimAsync(Guid userId, CreateUserClaimDto input)
    {
        var claim = ObjectMapper.Mapper.Map<UserClaim>(input);
        claim.UserId = userId;

        var result = await _userClaimRepository.AddClaimAsync(userId, claim);

        if (!result)
        {
            throw new UserException(userId.ToString(), VRLBioVeriSysDomainCode.UserUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.UserSuccessfullyUpdated);
    }

    public async Task<ApiResponse<bool>> RemoveClaimAsync(Guid userId, DeleteUserClaimDto input)
    {
        var claim = ObjectMapper.Mapper.Map<UserClaim>(input);
        claim.UserId = userId;

        var result = await _userClaimRepository.RemoveClaimAsync(userId, claim);

        if (!result)
        {
            throw new UserException(userId.ToString(), VRLBioVeriSysDomainCode.UserUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.UserSuccessfullyUpdated);
    }

    public async Task<ApiResponse<bool>> ReplaceClaimsAsync(Guid userId, List<UpdateUserClaimDto> input)
    {
        var claims = ObjectMapper.Mapper.Map<List<UserClaim>>(input);

        foreach (var claim in claims)
        {
            claim.UserId = userId;
        }

        var result = await _userClaimRepository.ReplaceClaimsAsync(userId, claims);

        if (!result)
        {
            throw new UserException(userId.ToString(), VRLBioVeriSysDomainCode.UserUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.UserSuccessfullyUpdated);
    }
}

