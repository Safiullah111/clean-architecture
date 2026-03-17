using Microsoft.EntityFrameworkCore;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Common.Expections.BusinessExceptions;
using VRLBioVeriSys.Application.Services.Contract.BiometricDevices;
using VRLBioVeriSys.Domain.Configurations.GenericRepository;
using VRLBioVeriSys.Domain.Shared;
using VRLBioVeriSys.EntityFrameWork.Configurations.UnitOfWork;
using VRLBioVeriSys.Application.Contract.Localization;
using VRLBIOVERISYS.Domain.Services.BiometricDevices;

namespace VRLBioVeriSys.Application.Services.BiometricDevices;

public class BiometricDeviceAppService : IBiometricDeviceAppService
{
    private readonly IRepositoryBase<BiometricDevice, Guid> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public BiometricDeviceAppService(
        IRepositoryBase<BiometricDevice, Guid> repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<BiometricDeviceDto?>> GetAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
        {
            return ApiResponse<BiometricDeviceDto?>.Fail(new ApiError
            {
                Code = VRLBioVeriSysDomainCode.BiometricDeviceNotFound,
                Entity = nameof(BiometricDevice),
                Message = L.Get(VRLBioVeriSysDomainCode.BiometricDeviceNotFound, id)
            });
        }

        var dto = new BiometricDeviceDto
        {
            Id = entity.Id,
            DeviceName = entity.DeviceName,
            DeviceMacAddress = entity.DeviceMacAddress,
            SerialNumber = entity.SerialNumber,
            Location = entity.Location,
            IsActive = entity.IsActive
        };

        return ApiResponse<BiometricDeviceDto?>.Ok(dto);
    }

    public async Task<ApiResponse<List<BiometricDeviceDto>>> GetListAsync(GetBiometricDeviceListDto input)
    {
        var query = _repository.GetAll();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            query = query.Where(d =>
                d.DeviceName.Contains(input.Filter) ||
                d.DeviceMacAddress.Contains(input.Filter));
        }

        query = query
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var entities = await query.ToListAsync();

        var list = entities
            .Select(d => new BiometricDeviceDto
            {
                Id = d.Id,
                DeviceName = d.DeviceName,
                DeviceMacAddress = d.DeviceMacAddress,
                SerialNumber = d.SerialNumber,
                Location = d.Location,
                IsActive = d.IsActive
            })
            .ToList();

        return ApiResponse<List<BiometricDeviceDto>>.Ok(list);
    }

    public async Task<ApiResponse<Guid>> CreateAsync(CreateBiometricDeviceDto input)
    {
        var existing = await _repository.GetAll().FirstOrDefaultAsync(
            x => x.DeviceMacAddress == input.DeviceMacAddress);

        if (existing != null)
        {
            throw new UserFriendlyException(input.DeviceName, VRLBioVeriSysDomainCode.BiometricDeviceAlreadyExists);
        }
        var entity = new BiometricDevice
        {
            Id = Guid.NewGuid(),
            DeviceName = input.DeviceName,
            DeviceMacAddress = input.DeviceMacAddress,
            SerialNumber = input.SerialNumber,
            Location = input.Location,
            IsActive = input.IsActive
        };

        await _repository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<Guid>.Ok(entity.Id, VRLBioVeriSysDomainCode.BiometricDeviceSuccessfullyCreated);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(Guid id, UpdateBiometricDeviceDto input)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
        {
            return ApiResponse<bool>.Fail(new ApiError
            {
                Code = VRLBioVeriSysDomainCode.BiometricDeviceNotFound,
                Entity = nameof(BiometricDevice),
                Message = L.Get(VRLBioVeriSysDomainCode.BiometricDeviceNotFound, id)
            });
        }

        entity.DeviceName = input.DeviceName;
        entity.DeviceMacAddress = input.DeviceMacAddress;
        entity.SerialNumber = input.SerialNumber;
        entity.Location = input.Location;
        entity.IsActive = input.IsActive;

        _repository.UpdateAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.BiometricDeviceSuccessfullyUpdated);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
        {
            return ApiResponse<bool>.Fail(new ApiError
            {
                Code = VRLBioVeriSysDomainCode.BiometricDeviceNotFound,
                Entity = nameof(BiometricDevice),
                Message = id.ToString()
            });
        }

        _repository.DeleteAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.BiometricDeviceDeletedSuccessfully);
    }
}
