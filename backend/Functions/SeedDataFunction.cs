using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Services;
using System.Net;
using System;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Functions
{
    public class SeedDataFunction
    {
        private readonly ILogger _logger;
        private readonly IServiceProvider _serviceProvider;

        public SeedDataFunction(ILoggerFactory loggerFactory, IServiceProvider serviceProvider)
        {
            _logger = loggerFactory.CreateLogger<SeedDataFunction>();
            _serviceProvider = serviceProvider;
        }

        [Function("SeedData")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
        {
            _logger.LogInformation("Iniciando seed de datos de prueba...");

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var seedService = new SeedDataService(context);

                await seedService.SeedAsync();

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("Datos de prueba creados exitosamente. Usuario admin: admin@heero.test / 123456");
                
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear datos de prueba");
                
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync($"Error: {ex.Message}");
                
                return errorResponse;
            }
        }
    }
}
