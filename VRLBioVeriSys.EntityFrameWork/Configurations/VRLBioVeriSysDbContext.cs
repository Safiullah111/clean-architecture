using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using VRLBioVeriSys.Domain.Services.Users;
using VRLBioVeriSys.EntityFrameWork.Identity;
using VRLBIOVERISYS.Domain.Services.BiometricDevices;
using VRLBIOVERISYS.EntityFrameWork.Configurations.Base;

namespace VRLBioVeriSys.EntityFrameWork.Configurations
{
    public class VRLBioVeriSysDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public DbSet<UserLoginHistory> UserLoginHistories => Set<UserLoginHistory>();
        public DbSet<BiometricDevice> BiometricDevices => Set<BiometricDevice>();

        public VRLBioVeriSysDbContext(DbContextOptions<VRLBioVeriSysDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyPluralizedTableNames();

            builder.Entity<UserLoginHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Source).HasConversion<string>();
                entity.Property(e => e.IpAddress).HasMaxLength(45);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.DeviceId).HasMaxLength(256);
                entity.Property(e => e.FailureReason).HasMaxLength(500);
            });
            builder.Entity<BiometricDevice>()
                    .HasIndex(x => x.DeviceMacAddress)
                    .IsUnique();
        }
    }
}