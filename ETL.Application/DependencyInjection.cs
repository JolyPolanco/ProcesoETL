using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETL.Application.Interfaces;
using ETL.Application.Interfaces.Db;
using ETL.Application.Services;
using ETL.Application.Services.Db;
using Microsoft.Extensions.DependencyInjection;
namespace ETL.Application
{
    public static class DependencyInjection
    { 

        public static void AddApplicationLayer(this IServiceCollection services)
        {
            services.AddScoped<IEProcesor, EProcessor>();
            services.AddScoped<IDbCustomerLoader, DbCustomerLoader>();
            services.AddScoped<IDbOrderLoader, DbOrderLoader>();
            services.AddScoped<IDbProductLoader, DbProductLoader>();
            services.AddScoped<IExtractorOrquestrator, ExtractorOrquestrator>();
            services.AddScoped<ICsvLoaderOrquestrator, CsvLoaderOrquestrator>();
            services.AddScoped<ITempFileSaver, TempFileSaver>();
            services.AddScoped<IDataWhHandler, DataWhHandler>();
            services.AddScoped<IStagingReader, JsonStagingReader>();

            

        }
    }
}
