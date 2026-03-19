using ETL.Application.Interfaces;
using ETL.Core.Interfaces;
using ETL.Core.Interfaces.Db;
using ETL.Core.Interfaces.Dwh;
using ETL.Infraestructure.Contexts;
using ETL.Infraestructure.ExternalServices;
using ETL.Infraestructure.Repositories.Db;
using ETL.Infraestructure.Repositories.Dwh;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using proceso_etl.Models;


namespace ETL.Infraestructure
{
    public static class DependencyInjection
    {

       
            public static void AddInfraestructureLayer(this IServiceCollection services, IConfiguration config)
            {
            services.AddScoped(typeof(IApiExtractor<>), typeof(ApiExtractor<>));
            services.AddHttpClient();
            // DB transaccional
            var connectionString = config.GetConnectionString("SalesDb");
            services.AddScoped(typeof(IGenericRepository<>), typeof(DbGenericRepository<>));
            services.AddScoped(typeof(IDwRepository<>), typeof(DwGenericRepository<>));


            services.AddScoped<IDbCategoryRepository, DbCategoryRepository>();
            services.AddScoped<IDbCityRepository, DbCityRepository>();
            services.AddScoped<IDbCountrytRepository, DbCountryRepository>();
            services.AddScoped<IDbOrderDetailsRepository, DbOrderDetailsRepository>();
            services.AddScoped<IDbOrderStatusRepository, DbOrderStatusRepository>();
            services.AddScoped<IDbPhoneRepository, DbPhoneRepository>();
            services.AddScoped<IDbCustomerRepository, DbCustomerRepository>();
            services.AddScoped<IDbProductRepository, DbProductRepository>();
            services.AddScoped<IDbOrderRepository, DbOrderRepository>();



            services.AddDbContext<SalesDBContext>(options =>
                    options.UseSqlServer(connectionString));




                // Data Warehouse
                var connectionString2 = config.GetConnectionString("SalesDW");

                services.AddDbContext<AnalyticDbContext>(options =>
                options.UseSqlServer(connectionString2));

            services.AddScoped<IDwCustomerRepository, DwCustomerRepository>();
            services.AddScoped<IDwLocationRepository, DwLocationRepository>();
            services.AddScoped<IDwOrderStatusRepository, DwOrderStatusRepository>();
            services.AddScoped<IDwSaleRepository, DwSaleRepository>();
            services.AddScoped<IDwTimeRepository, DwTimeRepository>();
            services.AddScoped<IDwProductRepository, DwProductRepository>();

            services.AddScoped(typeof(IApiExtractor<>), typeof(ApiExtractor<>));








        }



    }
}
