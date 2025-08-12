using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        
        // Configurar Entity Framework
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings:DefaultConnection");
        if (string.IsNullOrEmpty(connectionString))
        {
            // Para desarrollo local
            connectionString = "Server=(localdb)\\mssqllocaldb;Database=HeeroBusinessApp;Trusted_Connection=true;MultipleActiveResultSets=true";
        }
        
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));
            
        // Registrar servicios
        services.AddScoped<AuthService>();
        services.AddScoped<ServiceService>();
        services.AddScoped<SubscriptionService>();
        services.AddScoped<AppointmentService>();
        services.AddScoped<AdminService>();
        services.AddScoped<BusinessProfileService>();
        services.AddScoped<CustomerProfileService>();
        services.AddScoped<PaymentService>();
        services.AddScoped<NotificationService>();
        services.AddScoped<EmployeeService>();
        services.AddScoped<SeedDataService>();
    })
    .Build();

// Inicializar la base de datos y cargar datos de prueba automáticamente
await InitializeDatabaseAsync(host.Services);

await host.RunAsync();

static async Task InitializeDatabaseAsync(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var seedDataService = scope.ServiceProvider.GetRequiredService<SeedDataService>();
    
    try
    {
        // Asegurar que la base de datos existe
        await context.Database.EnsureCreatedAsync();
        
        // Verificar si ya hay datos
        var hasData = await context.Users.AnyAsync() || 
                     await context.Services.AnyAsync() || 
                     await context.ServiceCategories.AnyAsync();
        
        if (!hasData)
        {
            Console.WriteLine("Cargando datos de prueba automáticamente...");
            await seedDataService.SeedAsync();
            Console.WriteLine("Datos de prueba cargados exitosamente.");
        }
        else
        {
            Console.WriteLine("La base de datos ya contiene datos. No se cargarán datos de prueba.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al inicializar la base de datos: {ex.Message}");
    }
}
