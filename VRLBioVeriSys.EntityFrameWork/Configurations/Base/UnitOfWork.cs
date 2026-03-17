using VRLBioVeriSys.EntityFrameWork.Configurations.UnitOfWork;

namespace VRLBioVeriSys.EntityFrameWork.Configurations.Base;

public class UnitOfWork : IUnitOfWork
{
    private readonly VRLBioVeriSysDbContext _context;

    public UnitOfWork(VRLBioVeriSysDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}