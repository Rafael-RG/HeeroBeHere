using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using subscription_booking_app.backend.Services;
using System;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Functions
{
    public class NotificationFunctions
    {
        private readonly AppDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly ILogger<NotificationFunctions> _logger;

        public NotificationFunctions(AppDbContext context, ILogger<NotificationFunctions> logger)
        {
            _context = context;
            _notificationService = new NotificationService(context);
            _logger = logger;
        }

        [Function("GetNotificationTemplates")]
        public async Task<HttpResponseData> GetNotificationTemplates(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "notification-templates/{businessId}")] HttpRequestData req,
            string businessId)
        {
            try
            {
                if (!Guid.TryParse(businessId, out var businessGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business ID format");
                    return badResponse;
                }

                var templates = await _notificationService.GetNotificationTemplatesAsync(businessGuid);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(templates));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notification templates");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetNotificationTemplate")]
        public async Task<HttpResponseData> GetNotificationTemplate(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "notification-templates/single/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var templateGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid template ID format");
                    return badResponse;
                }

                var template = await _notificationService.GetNotificationTemplateAsync(templateGuid);
                
                if (template == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Notification template not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(template));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notification template");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("CreateNotificationTemplate")]
        public async Task<HttpResponseData> CreateNotificationTemplate(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notification-templates")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var template = JsonSerializer.Deserialize<NotificationTemplate>(requestBody);

                if (template == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid notification template data");
                    return badResponse;
                }

                var createdTemplate = await _notificationService.CreateNotificationTemplateAsync(template);
                
                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(createdTemplate));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating notification template");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdateNotificationTemplate")]
        public async Task<HttpResponseData> UpdateNotificationTemplate(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "notification-templates/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var templateGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid template ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var template = JsonSerializer.Deserialize<NotificationTemplate>(requestBody);

                if (template == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid notification template data");
                    return badResponse;
                }

                var updatedTemplate = await _notificationService.UpdateNotificationTemplateAsync(templateGuid, template);
                
                if (updatedTemplate == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Notification template not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(updatedTemplate));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating notification template");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("DeleteNotificationTemplate")]
        public async Task<HttpResponseData> DeleteNotificationTemplate(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "notification-templates/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var templateGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid template ID format");
                    return badResponse;
                }

                var deleted = await _notificationService.DeleteNotificationTemplateAsync(templateGuid);
                
                if (!deleted)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Notification template not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting notification template");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("SendNotification")]
        public async Task<HttpResponseData> SendNotification(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notifications/send")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var notificationRequest = JsonSerializer.Deserialize<SendNotificationRequest>(requestBody);

                if (notificationRequest == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid notification request data");
                    return badResponse;
                }

                await _notificationService.SendNotificationAsync(
                    notificationRequest.AppointmentId, 
                    notificationRequest.CustomerId, 
                    notificationRequest.Type, 
                    notificationRequest.Channel);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending notification");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("ScheduleReminder")]
        public async Task<HttpResponseData> ScheduleReminder(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notifications/schedule-reminder")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var reminderRequest = JsonSerializer.Deserialize<ScheduleReminderRequest>(requestBody);

                if (reminderRequest == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid reminder request data");
                    return badResponse;
                }

                await _notificationService.ScheduleReminderAsync(
                    reminderRequest.AppointmentId, 
                    reminderRequest.HoursBeforeAppointment);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scheduling reminder");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetNotificationLogs")]
        public async Task<HttpResponseData> GetNotificationLogs(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "notification-logs/{appointmentId}")] HttpRequestData req,
            string appointmentId)
        {
            try
            {
                if (!Guid.TryParse(appointmentId, out var appointmentGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid appointment ID format");
                    return badResponse;
                }

                var logs = await _notificationService.GetNotificationLogsAsync(appointmentGuid);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(logs));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting notification logs");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetAllNotificationLogs")]
        public async Task<HttpResponseData> GetAllNotificationLogs(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "notification-logs")] HttpRequestData req)
        {
            try
            {
                var logs = await _notificationService.GetAllNotificationLogsAsync();
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(logs));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all notification logs");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("SendBulkReminders")]
        public async Task<HttpResponseData> SendBulkReminders(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notifications/bulk-reminders")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var bulkRequest = JsonSerializer.Deserialize<BulkRemindersRequest>(requestBody);

                if (bulkRequest == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid bulk reminders request data");
                    return badResponse;
                }

                await _notificationService.SendBulkRemindersAsync();

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending bulk reminders");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("TestNotification")]
        public async Task<HttpResponseData> TestNotification(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "notifications/test")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var testRequest = JsonSerializer.Deserialize<TestNotificationRequest>(requestBody);

                if (testRequest == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid test notification request data");
                    return badResponse;
                }

                var success = await _notificationService.SendTestNotificationAsync(
                    testRequest.TemplateId, 
                    testRequest.TestRecipient, 
                    testRequest.Channel);

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(new { Success = success }));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending test notification");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }
    }

    // DTOs para las requests
    public class SendNotificationRequest
    {
        public Guid AppointmentId { get; set; }
        public Guid CustomerId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
    }

    public class ScheduleReminderRequest
    {
        public Guid AppointmentId { get; set; }
        public int HoursBeforeAppointment { get; set; } = 24;
    }

    public class BulkRemindersRequest
    {
        public DateTime? TargetDate { get; set; }
    }

    public class TestNotificationRequest
    {
        public Guid TemplateId { get; set; }
        public string TestRecipient { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
    }
}
