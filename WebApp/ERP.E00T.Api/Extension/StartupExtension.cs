using ERP.Base;
using ERP.DataModel;
using ERP.E00T.DataConnect;
using ERP.E00T.Repo;
using ERP.E00T.Service;
using Microsoft.EntityFrameworkCore;

namespace ERP.E00T.Api
{
    public static class StartupExtension
    {
        public static IServiceCollection E00TDependencyInjection(this IServiceCollection services)
        {
            // Inject Dependencies
            services.AddScoped<DbContext, E00TContext>();

            // District
            services.AddTransient<IService<E00T_District>, DistrictService>();

            services.AddTransient(typeof(IUnitOfWork<E00T_District>), typeof(UnitOfWork<E00T_District>));

            services.AddTransient<IRepository<E00T_District>, DistrictRepository>();

            // GioiThieu
            services.AddTransient<IService<E00T_GioiThieu>, GioiThieuService>();

            services.AddTransient(typeof(IUnitOfWork<E00T_GioiThieu>), typeof(UnitOfWork<E00T_GioiThieu>));

            services.AddTransient<IRepository<E00T_GioiThieu>, GioiThieuRepository>();

            services.AddTransient<IService<E00T_GioiThieu_CT>, GioiThieuCTService>();

            services.AddTransient(typeof(IUnitOfWork<E00T_GioiThieu_CT>), typeof(UnitOfWork<E00T_GioiThieu_CT>));

            services.AddTransient<IRepository<E00T_GioiThieu_CT>, GioiThieuCTRepository>();

            services.AddTransient<IGioiThieuCTRepository, GioiThieuCTRepository>();

            // PriceTable_Info
            services.AddTransient<IService<E00T_PriceTable_Info>, PriceTableService>();

            services.AddTransient(typeof(IUnitOfWork<E00T_PriceTable_Info>), typeof(UnitOfWork<E00T_PriceTable_Info>));

            services.AddTransient<IRepository<E00T_PriceTable_Info>, PriceTableRepository>();

            services.AddTransient<IPriceTableRepository, PriceTableRepository>();
            //Product
            services.AddTransient<IService<E00T_Product>, ProductService>();

            services.AddTransient(typeof(IUnitOfWork<E00T_Product>), typeof(UnitOfWork<E00T_Product>));

            services.AddTransient<IRepository<E00T_Product>, ProductRepository>();

            //services.AddTransient<IProductRepository, ProductRepository>();

            services.AddTransient<IService<E00T_ProductUnit>, ProductUnitService>();

            services.AddTransient(typeof(IUnitOfWork<E00T_ProductUnit>), typeof(UnitOfWork<E00T_ProductUnit>));

            services.AddTransient<IRepository<E00T_ProductUnit>, ProductUnitRepository>();

            //services.AddTransient<IProductUnitRepository, ProductUnitRepository>();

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
