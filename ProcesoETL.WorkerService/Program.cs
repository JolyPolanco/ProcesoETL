using ETL.Application;
using ETL.Application.Interfaces;
using ETL.Infraestructure;
using ProcesoETL.WorkerService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddApplicationLayer();

builder.Services.AddInfraestructureLayer(builder.Configuration);
builder.Services.AddHostedService<Worker>();



var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var csvForLoad = scope.ServiceProvider
        .GetRequiredService<ICsvLoaderOrquestrator>();

    await csvForLoad.LoadAllCsvs();
}

host.Run();
