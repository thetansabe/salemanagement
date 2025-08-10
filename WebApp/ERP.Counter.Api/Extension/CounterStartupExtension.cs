using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using ERP.Counter.DataConnect;
using ERP.Base;
using ERP.Counter.Repo;
using ERP.Counter.Service;
using ERP.DataModel;

namespace ERP.Counter.Api
{
    public static class CounterStartupExtension
    {
        public static IServiceCollection CounterDependencyInjection(this IServiceCollection services)
        {
            // Inject dependencies
            services.AddScoped<DbContext, CounterContext>();

            // Counter:
            services.AddTransient<IService<Counter_>, CounterService>();

            services.AddTransient(typeof(IUnitOfWork<Counter_>), typeof(UnitOfWork<Counter_>));

            services.AddTransient<IRepository<Counter_>, Counter_Repository>();

            services.AddTransient<ICounter_Repository, Counter_Repository>();

            // Counter_Doituong
            services.AddTransient<IService<Counter_Doituong>, CounterDoiTuongService>();

            services.AddTransient(typeof(IUnitOfWork<Counter_Doituong>), typeof(UnitOfWork<Counter_Doituong>));

            services.AddTransient<IRepository<Counter_Doituong>, Counter_DoituongRepository>();

            services.AddTransient<ICounter_DoituongRepository, Counter_DoituongRepository>();

            return services;
        }

        public static void AutoUpdateDb<T>(this IApplicationBuilder app) where T : DbContext
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                serviceScope.ServiceProvider.GetService<T>().Database.Migrate();
            }
        }
    }
}
