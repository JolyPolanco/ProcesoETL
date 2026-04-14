using ETL.Application.Interfaces;
using ETL.Application.Services;

namespace ProcesoETL.WorkerService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var extractor = scope.ServiceProvider
                            .GetRequiredService<IExtractorOrquestrator>();

                        var dwHandler = scope.ServiceProvider
                            .GetRequiredService<IDataWhHandler>();

                        _logger.LogInformation("===== ETL START =====");

                        // 1. EXTRACT 
                        await extractor.Extract();
                        _logger.LogInformation("Extraction completed");

                        // 2. TRANSFORM 
                        await dwHandler.RunAsync();
                        _logger.LogInformation("DW Load completed");

                        _logger.LogInformation("===== ETL END =====");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error en el proceso ETL");
                }

                // Ejecutar cada cierto tiempo (ej: 10 segundos)
                await Task.Delay(10000, stoppingToken);
            }
        }
    }
}