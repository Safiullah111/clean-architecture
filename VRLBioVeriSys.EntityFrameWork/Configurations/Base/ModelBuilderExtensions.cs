using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace VRLBIOVERISYS.EntityFrameWork.Configurations.Base;

public static class ModelBuilderExtensions
{
    public static void ApplyPluralizedTableNames(this ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entity.ClrType;

            if (clrType == null)
                continue;

            if (typeof(IdentityUser).IsAssignableFrom(clrType) ||
                typeof(IdentityRole).IsAssignableFrom(clrType) ||
                clrType.Namespace.Contains("Microsoft.AspNetCore.Identity"))
                continue;

            entity.SetTableName(clrType.Name.Pluralize());
        }
    }
}
