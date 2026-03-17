using Microsoft.EntityFrameworkCore;

namespace VRLBioVeriSys.EntityFrameWork.Configurations.Base
{
    public interface IDbContextProvider<TDbContext>
       where TDbContext : DbContext
    {
        TDbContext GetDbContext();
    }
}
