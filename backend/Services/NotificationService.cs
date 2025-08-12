using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context)
        {
            _context = context;
        }

        // Gestión de Templates
        public async Task<List<NotificationTemplate>> GetNotificationTemplatesAsync(Guid businessId)
        {
            return await _context.NotificationTemplates
                .Where(nt => nt.BusinessId == businessId && nt.IsActive)
                .OrderBy(nt => nt.Type)
                .ThenBy(nt => nt.Channel)
                .ToListAsync();
        }

        public async Task<NotificationTemplate?> GetNotificationTemplateAsync(Guid templateId)
        {
            return await _context.NotificationTemplates
                .FirstOrDefaultAsync(nt => nt.Id == templateId);
        }

        public async Task<NotificationTemplate?> GetTemplateAsync(Guid businessId, string type, string channel)
        {
            return await _context.NotificationTemplates
                .FirstOrDefaultAsync(nt => nt.BusinessId == businessId && nt.Type == type && nt.Channel == channel && nt.IsActive);
        }

        public async Task<NotificationTemplate> CreateNotificationTemplateAsync(NotificationTemplate template)
        {
            template.Id = Guid.NewGuid();
            template.CreatedAt = DateTime.UtcNow;
            template.UpdatedAt = DateTime.UtcNow;

            _context.NotificationTemplates.Add(template);
            await _context.SaveChangesAsync();
            return template;
        }

        public async Task<NotificationTemplate> CreateTemplateAsync(NotificationTemplate template)
        {
            return await CreateNotificationTemplateAsync(template);
        }

        public async Task<NotificationTemplate?> UpdateNotificationTemplateAsync(Guid templateId, NotificationTemplate templateData)
        {
            var template = await _context.NotificationTemplates.FindAsync(templateId);
            if (template == null) return null;

            template.Type = templateData.Type;
            template.Channel = templateData.Channel;
            template.Subject = templateData.Subject;
            template.Message = templateData.Message;
            template.IsActive = templateData.IsActive;
            template.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return template;
        }

        public async Task<NotificationTemplate?> UpdateTemplateAsync(Guid templateId, NotificationTemplate templateData)
        {
            return await UpdateNotificationTemplateAsync(templateId, templateData);
        }

        public async Task<bool> DeleteNotificationTemplateAsync(Guid templateId)
        {
            var template = await _context.NotificationTemplates.FindAsync(templateId);
            if (template == null) return false;

            _context.NotificationTemplates.Remove(template);
            await _context.SaveChangesAsync();
            return true;
        }

        // Gestión de Notificaciones
        public async Task<NotificationLog> CreateNotificationLogAsync(NotificationLog notificationLog)
        {
            notificationLog.Id = Guid.NewGuid();
            notificationLog.CreatedAt = DateTime.UtcNow;

            _context.NotificationLogs.Add(notificationLog);
            await _context.SaveChangesAsync();
            return notificationLog;
        }

        public async Task<bool> UpdateNotificationStatusAsync(Guid notificationId, string status, string? errorMessage = null)
        {
            var notification = await _context.NotificationLogs.FindAsync(notificationId);
            if (notification == null) return false;

            notification.Status = status;
            if (status == "sent")
            {
                notification.SentAt = DateTime.UtcNow;
            }
            if (!string.IsNullOrEmpty(errorMessage))
            {
                notification.ErrorMessage = errorMessage;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<NotificationLog>> GetNotificationLogsByAppointmentAsync(Guid appointmentId)
        {
            return await _context.NotificationLogs
                .Where(nl => nl.AppointmentId == appointmentId)
                .OrderByDescending(nl => nl.CreatedAt)
                .ToListAsync();
        }

        // Envío de notificaciones específicas
        public async Task<bool> SendAppointmentReminderAsync(Guid appointmentId)
        {
            var appointment = await _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null) return false;

            var customerProfile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == appointment.UserId);

            if (customerProfile == null) return false;

            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.AdminId == appointment.Service.CreatedByUserId);

            if (businessProfile == null) return false;

            // Buscar template de recordatorio
            var emailTemplate = await GetTemplateAsync(businessProfile.Id, "appointment_reminder", "email");
            var whatsappTemplate = await GetTemplateAsync(businessProfile.Id, "appointment_reminder", "whatsapp");

            var tasks = new List<Task>();

            // Enviar por email si está configurado
            if (businessProfile.SendEmailReminders && emailTemplate != null)
            {
                tasks.Add(SendEmailNotificationAsync(appointment, customerProfile, emailTemplate));
            }

            // Enviar por WhatsApp si está configurado
            if (businessProfile.SendWhatsAppReminders && whatsappTemplate != null && !string.IsNullOrEmpty(customerProfile.Phone))
            {
                tasks.Add(SendWhatsAppNotificationAsync(appointment, customerProfile, whatsappTemplate));
            }

            await Task.WhenAll(tasks);
            return true;
        }

        public async Task<bool> SendAppointmentConfirmationAsync(Guid appointmentId)
        {
            var appointment = await _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null) return false;

            var customerProfile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == appointment.UserId);

            if (customerProfile == null) return false;

            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.AdminId == appointment.Service.CreatedByUserId);

            if (businessProfile == null) return false;

            // Buscar templates de confirmación
            var emailTemplate = await GetTemplateAsync(businessProfile.Id, "appointment_confirmation", "email");
            var whatsappTemplate = await GetTemplateAsync(businessProfile.Id, "appointment_confirmation", "whatsapp");

            var tasks = new List<Task>();

            // Enviar confirmación por email
            if (emailTemplate != null)
            {
                tasks.Add(SendEmailNotificationAsync(appointment, customerProfile, emailTemplate));
            }

            // Enviar confirmación por WhatsApp si hay número de teléfono
            if (whatsappTemplate != null && !string.IsNullOrEmpty(customerProfile.Phone))
            {
                tasks.Add(SendWhatsAppNotificationAsync(appointment, customerProfile, whatsappTemplate));
            }

            await Task.WhenAll(tasks);
            return true;
        }

        private async Task SendEmailNotificationAsync(Appointment appointment, CustomerProfile customer, NotificationTemplate template)
        {
            try
            {
                var message = ReplaceNotificationPlaceholders(template.Message, appointment, customer);
                var subject = ReplaceNotificationPlaceholders(template.Subject, appointment, customer);

                // Aquí se integraría con el servicio de email real (SendGrid, etc.)
                // Por ahora solo creamos el log
                var notificationLog = new NotificationLog
                {
                    AppointmentId = appointment.Id,
                    CustomerId = customer.Id,
                    Type = template.Type,
                    Channel = "email",
                    Status = "sent", // En producción sería "pending" hasta confirmar envío
                    Message = message,
                    SentAt = DateTime.UtcNow,
                    ScheduledFor = DateTime.UtcNow
                };

                await CreateNotificationLogAsync(notificationLog);
            }
            catch (Exception ex)
            {
                var errorLog = new NotificationLog
                {
                    AppointmentId = appointment.Id,
                    CustomerId = customer.Id,
                    Type = template.Type,
                    Channel = "email",
                    Status = "failed",
                    Message = template.Message,
                    ErrorMessage = ex.Message,
                    ScheduledFor = DateTime.UtcNow
                };

                await CreateNotificationLogAsync(errorLog);
            }
        }

        private async Task SendWhatsAppNotificationAsync(Appointment appointment, CustomerProfile customer, NotificationTemplate template)
        {
            try
            {
                var message = ReplaceNotificationPlaceholders(template.Message, appointment, customer);

                // Aquí se integraría con la API de WhatsApp Business
                // Por ahora solo creamos el log
                var notificationLog = new NotificationLog
                {
                    AppointmentId = appointment.Id,
                    CustomerId = customer.Id,
                    Type = template.Type,
                    Channel = "whatsapp",
                    Status = "sent", // En producción sería "pending" hasta confirmar envío
                    Message = message,
                    SentAt = DateTime.UtcNow,
                    ScheduledFor = DateTime.UtcNow
                };

                await CreateNotificationLogAsync(notificationLog);
            }
            catch (Exception ex)
            {
                var errorLog = new NotificationLog
                {
                    AppointmentId = appointment.Id,
                    CustomerId = customer.Id,
                    Type = template.Type,
                    Channel = "whatsapp",
                    Status = "failed",
                    Message = template.Message,
                    ErrorMessage = ex.Message,
                    ScheduledFor = DateTime.UtcNow
                };

                await CreateNotificationLogAsync(errorLog);
            }
        }

        private string ReplaceNotificationPlaceholders(string template, Appointment appointment, CustomerProfile customer)
        {
            return template
                .Replace("{CustomerName}", $"{customer.FirstName} {customer.LastName}")
                .Replace("{ServiceName}", appointment.Service?.Name ?? "")
                .Replace("{AppointmentDate}", appointment.AppointmentDate.ToString("dd/MM/yyyy"))
                .Replace("{AppointmentTime}", appointment.AppointmentDate.ToString("HH:mm"))
                .Replace("{CustomerFirstName}", customer.FirstName)
                .Replace("{CustomerLastName}", customer.LastName);
        }

        // Programar recordatorios automáticos
        public async Task<List<Appointment>> GetAppointmentsForRemindersAsync()
        {
            var now = DateTime.UtcNow;
            var reminderWindow = now.AddHours(24); // Próximas 24 horas por defecto

            return await _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Service)
                .Where(a => a.AppointmentDate > now && 
                           a.AppointmentDate <= reminderWindow && 
                           a.Status == "Confirmed")
                .ToListAsync();
        }

        public async Task<bool> ProcessAutomaticRemindersAsync()
        {
            var appointmentsToRemind = await GetAppointmentsForRemindersAsync();
            
            foreach (var appointment in appointmentsToRemind)
            {
                // Verificar si ya se envió recordatorio
                var existingReminder = await _context.NotificationLogs
                    .AnyAsync(nl => nl.AppointmentId == appointment.Id && 
                                  nl.Type == "appointment_reminder" && 
                                  nl.Status == "sent");

                if (!existingReminder)
                {
                    await SendAppointmentReminderAsync(appointment.Id);
                }
            }

            return true;
        }

        // Métodos adicionales para Azure Functions
        public async Task<bool> SendNotificationAsync(Guid appointmentId, Guid customerId, string type, string channel)
        {
            try
            {
                if (type == "appointment_reminder")
                {
                    return await SendAppointmentReminderAsync(appointmentId);
                }
                else if (type == "appointment_confirmation")
                {
                    return await SendAppointmentConfirmationAsync(appointmentId);
                }
                
                // Para otros tipos, crear un log básico
                var notificationLog = new NotificationLog
                {
                    AppointmentId = appointmentId,
                    CustomerId = customerId,
                    Type = type,
                    Channel = channel,
                    Status = "sent",
                    Message = $"Notification sent via {channel}",
                    SentAt = DateTime.UtcNow,
                    ScheduledFor = DateTime.UtcNow
                };

                await CreateNotificationLogAsync(notificationLog);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ScheduleReminderAsync(Guid appointmentId, int hoursBeforeAppointment)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null) return false;

            var scheduledTime = appointment.AppointmentDate.AddHours(-hoursBeforeAppointment);

            // Crear un log programado
            var notificationLog = new NotificationLog
            {
                AppointmentId = appointmentId,
                Type = "appointment_reminder",
                Channel = "email",
                Status = "scheduled",
                Message = $"Recordatorio programado para {hoursBeforeAppointment} horas antes",
                ScheduledFor = scheduledTime
            };

            await CreateNotificationLogAsync(notificationLog);
            return true;
        }

        public async Task<List<NotificationLog>> GetNotificationLogsAsync(Guid businessId)
        {
            // Obtener logs de notificaciones para un negocio específico
            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.Id == businessId);

            if (businessProfile == null) return new List<NotificationLog>();

            var appointmentIds = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.Service.CreatedByUserId == businessProfile.AdminId)
                .Select(a => a.Id)
                .ToListAsync();

            return await _context.NotificationLogs
                .Where(nl => appointmentIds.Contains(nl.AppointmentId))
                .OrderByDescending(nl => nl.CreatedAt)
                .Take(100) // Limitar resultados
                .ToListAsync();
        }

        public async Task<List<NotificationLog>> GetAllNotificationLogsAsync()
        {
            return await _context.NotificationLogs
                .OrderByDescending(nl => nl.CreatedAt)
                .Take(100) // Limitar resultados
                .ToListAsync();
        }

        public async Task<bool> SendBulkRemindersAsync()
        {
            return await ProcessAutomaticRemindersAsync();
        }

        public async Task<bool> SendTestNotificationAsync(Guid templateId, string recipient, string channel)
        {
            try
            {
                var template = await GetNotificationTemplateAsync(templateId);
                if (template == null) return false;

                var testLog = new NotificationLog
                {
                    Type = "test",
                    Channel = channel,
                    Status = "sent",
                    Message = $"Test message to {recipient}: {template.Message}",
                    SentAt = DateTime.UtcNow,
                    ScheduledFor = DateTime.UtcNow
                };

                await CreateNotificationLogAsync(testLog);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
