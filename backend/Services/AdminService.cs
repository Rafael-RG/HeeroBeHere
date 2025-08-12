using Microsoft.EntityFrameworkCore;
using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Services
{
    public class AdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        // Crear servicio (solo para admins)
        public async Task<Service> CreateServiceAsync(Guid adminId, string name, string description, decimal price, TimeSpan duration)
        {
            // Verificar que el usuario es admin
            var admin = await _context.Users.FindAsync(adminId);
            if (admin == null || !admin.IsAdmin)
            {
                throw new UnauthorizedAccessException("Solo los administradores pueden crear servicios");
            }

            var service = new Service
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                Price = price,
                Duration = duration,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = adminId
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();
            return service;
        }

        // Obtener servicios del admin
        public async Task<List<Service>> GetAdminServicesAsync(Guid adminId)
        {
            return await _context.Services
                .Where(s => s.CreatedByUserId == adminId)
                .ToListAsync();
        }

        // Obtener todos los servicios activos (para clientes)
        public async Task<List<Service>> GetAllActiveServicesAsync()
        {
            return await _context.Services
                .Where(s => s.IsActive)
                .ToListAsync();
        }

        // Actualizar servicio (solo el admin que lo creó)
        public async Task<Service> UpdateServiceAsync(Guid adminId, Guid serviceId, string name, string description, decimal price, TimeSpan duration)
        {
            var service = await _context.Services.FindAsync(serviceId);
            
            if (service == null || service.CreatedByUserId != adminId)
            {
                return null; // No existe o no pertenece al admin
            }

            service.Name = name;
            service.Description = description;
            service.Price = price;
            service.Duration = duration;

            await _context.SaveChangesAsync();
            return service;
        }

        // Eliminar servicio (solo el admin que lo creó)
        public async Task<bool> DeleteServiceAsync(Guid adminId, Guid serviceId)
        {
            var service = await _context.Services.FindAsync(serviceId);
            
            if (service == null || service.CreatedByUserId != adminId)
            {
                return false; // No existe o no pertenece al admin
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return true;
        }

        // Obtener estadísticas del admin
        public async Task<object> GetAdminStatsAsync(Guid adminId)
        {
            var servicesCount = await _context.Services
                .CountAsync(s => s.CreatedByUserId == adminId);

            var appointmentsCount = await _context.Appointments
                .Join(_context.Services, a => a.ServiceId, s => s.Id, (a, s) => new { Appointment = a, Service = s })
                .CountAsync(x => x.Service.CreatedByUserId == adminId);

            var activeSubscriptions = await _context.Subscriptions
                .CountAsync(s => s.IsActive);

            return new
            {
                TotalServices = servicesCount,
                TotalAppointments = appointmentsCount,
                ActiveSubscriptions = activeSubscriptions
            };
        }
    }
}
