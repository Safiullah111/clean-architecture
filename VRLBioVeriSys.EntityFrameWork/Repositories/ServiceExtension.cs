using VRLBioVeriSys.EntityFrameWork.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VRLBioVeriSys.Domain.Configurations.GenericRepository;
using VRLBioVeriSys.EntityFrameWork.Configurations.Base;

namespace VRLBioVeriSys.EntityFrameWork.Repositories
{
    public static class ServiceCollectionExtensions
    {
        public static void AddGenericRepositories<TContext>(this IServiceCollection services, params Type[] entityTypes)
            where TContext : DbContext
        {
            foreach (var entityType in entityTypes)
            {
                var repoType = typeof(RepositoryBase<,,>).MakeGenericType(entityType, typeof(Guid), typeof(TContext));
                var interfaceType = typeof(IRepositoryBase<,>).MakeGenericType(entityType, typeof(Guid));

                services.AddScoped(interfaceType, repoType);
            }
        }
    }
}