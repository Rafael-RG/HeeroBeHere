using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Services
{
    public class AppointmentService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AppointmentService> _logger;

        public AppointmentService(AppDbContext context, ILogger<AppointmentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Crear una nueva cita
        public async Task<Appointment> CreateAppointmentAsync(Guid userId, Guid serviceId, DateTime appointmentDate, string notes)
        {
            // Verificar que el slot esté disponible
            var existingAppointment = await _context.Appointments
                .FirstOrDefaultAsync(a => 
                    a.ServiceId == serviceId && 
                    a.AppointmentDate == appointmentDate &&
                    a.Status != "Cancelled");

            if (existingAppointment != null)
            {
                throw new InvalidOperationException("Este horario ya está ocupado");
            }

            // Verificar que el servicio existe
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null)
            {
                throw new InvalidOperationException("Servicio no encontrado");
            }

            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ServiceId = serviceId,
                AppointmentDate = appointmentDate,
                Status = "Confirmed",
                Notes = notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return appointment;
        }

        // Obtener citas de un usuario
        public async Task<List<Appointment>> GetUserAppointmentsAsync(Guid userId)
        {
            return await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        // Obtener citas de los servicios de un administrador
        public async Task<List<object>> GetAdminAppointmentsAsync(Guid adminId)
        {
            var appointments = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.User)
                .Where(a => a.Service.CreatedByUserId == adminId)
                .OrderByDescending(a => a.AppointmentDate)
                .Select(a => new
                {
                    id = a.Id,
                    userId = a.UserId,
                    userName = a.User.Username,
                    userEmail = a.User.Email,
                    serviceId = a.ServiceId,
                    serviceName = a.Service.Name,
                    appointmentDate = a.AppointmentDate,
                    status = a.Status,
                    notes = a.Notes,
                    createdAt = a.CreatedAt,
                    updatedAt = a.UpdatedAt
                })
                .ToListAsync();

            return appointments.Cast<object>().ToList();
        }

        // Actualizar estado de una cita (solo el admin del servicio puede hacerlo)
        public async Task<Appointment> UpdateAppointmentStatusAsync(Guid appointmentId, Guid adminId, string status)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => 
                    a.Id == appointmentId && 
                    a.Service.CreatedByUserId == adminId);

            if (appointment == null)
            {
                return null;
            }

            appointment.Status = status;
            appointment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return appointment;
        }

        // Obtener horarios disponibles para un servicio en una fecha específica
        public async Task<List<DateTime>> GetAvailableSlotsAsync(Guid serviceId, DateTime date)
        {
            _logger.LogInformation($"Getting available slots for service {serviceId} on date {date:yyyy-MM-dd}");

            // Verificar que el servicio existe
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null)
            {
                _logger.LogWarning($"Service {serviceId} not found");
                throw new InvalidOperationException("Servicio no encontrado");
            }

            _logger.LogInformation($"Service found: {service.Name}");

            // Obtener citas existentes para ese día
            var existingAppointments = await _context.Appointments
                .Where(a => 
                    a.ServiceId == serviceId && 
                    a.AppointmentDate.Date == date.Date &&
                    a.Status != "Cancelled")
                .Select(a => a.AppointmentDate)
                .ToListAsync();

            _logger.LogInformation($"Found {existingAppointments.Count} existing appointments for the day");

            // Generar slots de horarios (de 9 AM a 6 PM, cada hora)
            var availableSlots = new List<DateTime>();
            var startHour = 9;
            var endHour = 18;
            var now = DateTime.Now;

            _logger.LogInformation($"Current time: {now:yyyy-MM-dd HH:mm:ss}");

            for (int hour = startHour; hour < endHour; hour++)
            {
                var slot = new DateTime(date.Year, date.Month, date.Day, hour, 0, 0);
                
                // Para el día de hoy, solo agregar slots que no hayan pasado
                // Para días futuros, agregar todos los slots disponibles
                bool isSlotAvailable = true;
                
                if (date.Date == now.Date)
                {
                    // Si es hoy, verificar que la hora no haya pasado
                    isSlotAvailable = slot > now;
                    _logger.LogDebug($"Slot {slot:HH:mm} today - available: {isSlotAvailable}");
                }
                else if (date.Date < now.Date)
                {
                    // No permitir fechas pasadas
                    isSlotAvailable = false;
                    _logger.LogDebug($"Date {date:yyyy-MM-dd} is in the past - slot not available");
                }
                // Para fechas futuras, isSlotAvailable ya es true
                
                // Verificar que el slot no esté ocupado
                if (isSlotAvailable && !existingAppointments.Contains(slot))
                {
                    availableSlots.Add(slot);
                    _logger.LogDebug($"Added available slot: {slot:yyyy-MM-dd HH:mm}");
                }
                else if (existingAppointments.Contains(slot))
                {
                    _logger.LogDebug($"Slot {slot:HH:mm} is already booked");
                }
            }

            _logger.LogInformation($"Returning {availableSlots.Count} available slots");
            return availableSlots;
        }

        // Obtener todas las citas
        public async Task<List<Appointment>> GetAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.User)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        // Obtener cita por ID
        public async Task<Appointment> GetAppointmentByIdAsync(Guid id)
        {
            return await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        // Cancelar cita (usuario o admin)
        public async Task<bool> CancelAppointmentAsync(Guid appointmentId, Guid userId, bool isAdmin = false)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
            {
                return false;
            }

            // Verificar permisos: el usuario propietario o el admin del servicio
            if (!isAdmin && appointment.UserId != userId)
            {
                return false;
            }

            if (isAdmin && appointment.Service.CreatedByUserId != userId)
            {
                return false;
            }

            appointment.Status = "Cancelled";
            appointment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        // Obtener estadísticas para el admin
        public async Task<object> GetAdminAppointmentStatsAsync(Guid adminId)
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            var stats = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.Service.CreatedByUserId == adminId)
                .GroupBy(a => 1)
                .Select(g => new
                {
                    totalAppointments = g.Count(),
                    thisMonth = g.Count(a => a.CreatedAt >= startOfMonth),
                    confirmed = g.Count(a => a.Status == "Confirmed"),
                    completed = g.Count(a => a.Status == "Completed"),
                    cancelled = g.Count(a => a.Status == "Cancelled"),
                    pending = g.Count(a => a.Status == "Pending")
                })
                .FirstOrDefaultAsync();

            return stats ?? new
            {
                totalAppointments = 0,
                thisMonth = 0,
                confirmed = 0,
                completed = 0,
                cancelled = 0,
                pending = 0
            };
        }
    }
}