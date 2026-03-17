namespace VRLBioVeriSys.EntityFrameWork.Configurations.UnitOfWork;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}