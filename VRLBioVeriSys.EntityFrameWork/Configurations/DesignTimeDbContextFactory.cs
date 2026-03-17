using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace VRLBioVeriSys.EntityFrameWork.Configurations;

/// <summary>
/// Used by EF Core tools at design time (e.g. migrations) when the startup project cannot be built.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<VRLBioVeriSysDbContext>
{
    public VRLBioVeriSysDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        var webApiPath = Path.Combine(basePath, "VRLBioVeriSys.WebAPI");
        if (!Directory.Exists(webApiPath))
            webApiPath = Path.Combine(basePath, "..", "VRLBioVeriSys.WebAPI");

        var configuration = new ConfigurationBuilder()
            .SetBasePath(webApiPath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=VRLBioVeriSysV1;Username=postgres;Password=;";

        var optionsBuilder = new DbContextOptionsBuilder<VRLBioVeriSysDbContext>();
        optionsBuilder.UseNpgsql(connectionString, npgsql =>
        {
            npgsql.MigrationsAssembly("VRLBioVeriSys.EntityFrameWork");
        });

        return new VRLBioVeriSysDbContext(optionsBuilder.Options);
    }
}
