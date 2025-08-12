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
    public class BusinessProfileFunctions
    {
        private readonly AppDbContext _context;
        private readonly BusinessProfileService _businessProfileService;
        private readonly ILogger<BusinessProfileFunctions> _logger;

        public BusinessProfileFunctions(AppDbContext context, ILogger<BusinessProfileFunctions> logger)
        {
            _context = context;
            _businessProfileService = new BusinessProfileService(context);
            _logger = logger;
        }

        private void AddCorsHeaders(HttpResponseData response)
        {
            response.Headers.Add("Access-Control-Allow-Origin", "*");
            response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
            response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");
        }

        [Function("GetBusinessProfile")]
        public async Task<HttpResponseData> GetBusinessProfile(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);
            
            try
            {
                var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
                var adminIdStr = query["adminId"];
                
                if (string.IsNullOrEmpty(adminIdStr) || !Guid.TryParse(adminIdStr, out var adminGuid))
                {
                    response = req.CreateResponse(HttpStatusCode.BadRequest);
                    AddCorsHeaders(response);
                    await response.WriteStringAsync("AdminId parameter is required");
                    return response;
                }

                var businessProfile = await _businessProfileService.GetBusinessProfileByAdminIdAsync(adminGuid);
                
                response.Headers.Add("Content-Type", "application/json");
                
                if (businessProfile == null)
                {
                    await response.WriteStringAsync("null");
                }
                else
                {
                    await response.WriteStringAsync(JsonSerializer.Serialize(businessProfile));
                }
                
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting business profile");
                response = req.CreateResponse(HttpStatusCode.InternalServerError);
                AddCorsHeaders(response);
                await response.WriteStringAsync("Internal server error");
                return response;
            }
        }

        [Function("CreateBusinessProfile")]
        public async Task<HttpResponseData> CreateBusinessProfile(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "business-profile")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var businessProfile = JsonSerializer.Deserialize<BusinessProfile>(requestBody);

                if (businessProfile == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business profile data");
                    return badResponse;
                }

                // Verificar si ya existe un perfil para este admin
                var existingProfile = await _businessProfileService.GetBusinessProfileByAdminIdAsync(businessProfile.AdminId);
                if (existingProfile != null)
                {
                    var conflictResponse = req.CreateResponse(HttpStatusCode.Conflict);
                    await conflictResponse.WriteStringAsync("Business profile already exists for this admin");
                    return conflictResponse;
                }

                var createdProfile = await _businessProfileService.CreateBusinessProfileAsync(businessProfile);
                
                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(createdProfile));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating business profile");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdateBusinessProfile")]
        public async Task<HttpResponseData> UpdateBusinessProfile(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "business-profile/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var businessId))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business profile ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var businessProfile = JsonSerializer.Deserialize<BusinessProfile>(requestBody);

                if (businessProfile == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business profile data");
                    return badResponse;
                }

                var updatedProfile = await _businessProfileService.UpdateBusinessProfileAsync(businessId, businessProfile);
                
                if (updatedProfile == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Business profile not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(updatedProfile));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating business profile");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdateWorkingHours")]
        public async Task<HttpResponseData> UpdateWorkingHours(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "business-profile/{id}/working-hours")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var businessId))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business profile ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var workingHours = JsonSerializer.Deserialize<WorkingHoursUpdate>(requestBody);

                if (workingHours == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid working hours data");
                    return badResponse;
                }

                var updated = await _businessProfileService.UpdateWorkingHoursAsync(
                    businessId, workingHours.StartTime, workingHours.EndTime, workingHours.WorkingDays);

                if (!updated)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Business profile not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating working hours");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdatePaymentSettings")]
        public async Task<HttpResponseData> UpdatePaymentSettings(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "business-profile/{id}/payment-settings")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var businessId))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business profile ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var paymentSettings = JsonSerializer.Deserialize<PaymentSettingsUpdate>(requestBody);

                if (paymentSettings == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid payment settings data");
                    return badResponse;
                }

                var updated = await _businessProfileService.UpdatePaymentSettingsAsync(
                    businessId, paymentSettings.AllowOnlinePayments, 
                    paymentSettings.RequireAdvancePayment, paymentSettings.AdvancePaymentPercentage);

                if (!updated)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Business profile not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment settings");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdateNotificationSettings")]
        public async Task<HttpResponseData> UpdateNotificationSettings(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "business-profile/{id}/notification-settings")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var businessId))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business profile ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var notificationSettings = JsonSerializer.Deserialize<NotificationSettingsUpdate>(requestBody);

                if (notificationSettings == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid notification settings data");
                    return badResponse;
                }

                var updated = await _businessProfileService.UpdateNotificationSettingsAsync(
                    businessId, notificationSettings.SendEmailReminders, 
                    notificationSettings.SendWhatsAppReminders, notificationSettings.ReminderHours);

                if (!updated)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Business profile not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating notification settings");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetAllBusinessProfiles")]
        public async Task<HttpResponseData> GetAllBusinessProfiles(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);
            
            try
            {
                var businessProfiles = await _businessProfileService.GetAllBusinessProfilesAsync();
                
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(businessProfiles));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all business profiles");
                response = req.CreateResponse(HttpStatusCode.InternalServerError);
                AddCorsHeaders(response);
                await response.WriteStringAsync("Internal server error");
                return response;
            }
        }
    }

    // DTOs para las actualizaciones
    public class WorkingHoursUpdate
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string WorkingDays { get; set; } = string.Empty;
    }

    public class PaymentSettingsUpdate
    {
        public bool AllowOnlinePayments { get; set; }
        public bool RequireAdvancePayment { get; set; }
        public decimal AdvancePaymentPercentage { get; set; }
    }

    public class NotificationSettingsUpdate
    {
        public bool SendEmailReminders { get; set; }
        public bool SendWhatsAppReminders { get; set; }
        public int ReminderHours { get; set; }
    }
}
