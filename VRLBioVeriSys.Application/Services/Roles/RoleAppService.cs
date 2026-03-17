using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Common.Expections.BusinessExceptions;
using VRLBioVeriSys.Application.Contract.Services.Roles;
using VRLBioVeriSys.Domain.Services.Roles;
using VRLBioVeriSys.Domain.Shared;
using VRLBioVeriSys.Application.Common.Mapping;

namespace VRLBioVeriSys.Application.Services.Roles;

public class RoleAppService : IRoleAppService
{
    private readonly IRoleRepository _roleRepository;

    public RoleAppService(IRoleRepository repository)

    {
        _roleRepository = repository;
    }

    public async Task<ApiResponse<Guid>> CreateAsync(CreateRoleDto input)
    {
        var id = await _roleRepository.AddRoleAsync(new Role(Guid.NewGuid(), input.Name, input.Description));
        if (id == Guid.Empty)
        {
            throw new RoleAppServicesException(input.Name, VRLBioVeriSysDomainCode.RoleCreationFailed);
        }

        return ApiResponse<Guid>.Ok(id, VRLBioVeriSysDomainCode.RoleSuccessfullyCreated);
    }

    public async Task<ApiResponse<RoleDto>> GetAsync(Guid id)
    {
        Role? role = await _roleRepository.GetRoleAsync(id);

        if (role == null) throw new RoleAppServicesException(id.ToString(), VRLBioVeriSysDomainCode.RoleNotFound);

        return ApiResponse<RoleDto>.Ok(ObjectMapper.Mapper.Map<Role, RoleDto>(role));
    }

    public async Task<ApiResponse<List<RoleDto>>> GetListAsync(GetRoleListDto input)
    {
        List<Role> roles =
            await _roleRepository.GetListAsync(input.SkipCount, input.MaxResultCount, input.Sorting, input.Filter);
        long totalCount = await _roleRepository.GetCountAsync(filter: input.Filter);
        List<RoleDto> respons = ObjectMapper.Mapper.Map<List<RoleDto>>(roles);

        return ApiResponse<List<RoleDto>>.Ok(respons, VRLBioVeriSysDomainCode.RoleRetrievedSuccessfully);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(Guid id, UpdateRoleDto input)
    {
        var role = await _roleRepository.GetRoleAsync(id);
        if (role == null) throw new RoleAppServicesException(id.ToString(), VRLBioVeriSysDomainCode.RoleNotFound);

        if (!await _roleRepository.UpdateRoleAsync(id, role))
        {
            throw new RoleAppServicesException(id.ToString(), VRLBioVeriSysDomainCode.RoleSuccessfullyUpdated);
        }

        return ApiResponse<bool>.Ok(true);
    }

    public new async Task<ApiResponse<bool>> DeleteAsync(Guid id)
    {
        var role = await _roleRepository.GetRoleAsync(id);
        if (role == null) throw new RoleAppServicesException(id.ToString(), VRLBioVeriSysDomainCode.RoleNotFound);
        if (!await _roleRepository.DeleteRoleAsync(id))
        {
            throw new RoleAppServicesException(id.ToString(), VRLBioVeriSysDomainCode.RoleDeletionFailed);
        }

        return ApiResponse<bool>.Ok(true);
    }
}