using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using subscription_booking_app.backend.Services;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Functions
{
    public class AppointmentFunctions
    {
        private readonly ILogger _logger;
        private readonly AppointmentService _appointmentService;
        private readonly AdminService _adminService;

        public AppointmentFunctions(ILoggerFactory loggerFactory, AppointmentService appointmentService, AdminService adminService)
        {
            _logger = loggerFactory.CreateLogger<AppointmentFunctions>();
            _appointmentService = appointmentService;
            _adminService = adminService;
        }

        private void AddCorsHeaders(HttpResponseData response)
        {
            response.Headers.Add("Access-Control-Allow-Origin", "*");
            response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
            response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");
        }

        [Function("CreateAppointment")]
        public async Task<HttpResponseData> CreateAppointment([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
        {
            _logger.LogInformation("CreateAppointment function processed a request.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                _logger.LogInformation($"Request body received: {requestBody}");
                
                var request = JsonSerializer.Deserialize<CreateAppointmentRequest>(requestBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (request == null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("Invalid request body");
                    return response;
                }

                _logger.LogInformation($"Creating appointment - UserId: {request.UserId}, ServiceId: {request.ServiceId}, Date: {request.AppointmentDate}");

                // Verificar que el servicio existe y está activo
                var services = await _adminService.GetAllActiveServicesAsync();
                var service = services.FirstOrDefault(s => s.Id == request.ServiceId);
                
                if (service == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    await response.WriteStringAsync("Servicio no encontrado o no disponible");
                    return response;
                }

                var appointment = await _appointmentService.CreateAppointmentAsync(
                    request.UserId,
                    request.ServiceId,
                    request.AppointmentDate,
                    request.Notes ?? string.Empty
                );

                response.StatusCode = HttpStatusCode.Created;
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");
                
                var result = new
                {
                    id = appointment.Id,
                    userId = appointment.UserId,
                    serviceId = appointment.ServiceId,
                    serviceName = service.Name,
                    appointmentDate = appointment.AppointmentDate,
                    status = appointment.Status,
                    notes = appointment.Notes,
                    createdAt = appointment.CreatedAt
                };

                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                _logger.LogInformation($"Appointment created successfully with ID: {appointment.Id}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync($"Error interno del servidor: {ex.Message}");
                return response;
            }
        }

        [Function("GetUserAppointments")]
        public async Task<HttpResponseData> GetUserAppointments([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("GetUserAppointments function processed a request.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);

            try
            {
                var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
                var userIdStr = query["userId"];

                if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("UserId es requerido");
                    return response;
                }

                var appointments = await _appointmentService.GetUserAppointmentsAsync(userId);

                response.Headers.Add("Content-Type", "application/json; charset=utf-8");

                var result = appointments.Select(a => new
                {
                    id = a.Id,
                    serviceId = a.ServiceId,
                    appointmentDate = a.AppointmentDate,
                    status = a.Status,
                    notes = a.Notes,
                    createdAt = a.CreatedAt
                });

                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user appointments");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync("Error interno del servidor");
                return response;
            }
        }

        [Function("GetAdminAppointments")]
        public async Task<HttpResponseData> GetAdminAppointments([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("GetAdminAppointments function processed a request.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);

            try
            {
                var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
                var adminIdStr = query["adminId"];

                if (string.IsNullOrEmpty(adminIdStr) || !Guid.TryParse(adminIdStr, out var adminId))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("AdminId es requerido");
                    return response;
                }

                var appointments = await _appointmentService.GetAdminAppointmentsAsync(adminId);

                response.Headers.Add("Content-Type", "application/json; charset=utf-8");

                await response.WriteStringAsync(JsonSerializer.Serialize(appointments));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin appointments");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync("Error interno del servidor");
                return response;
            }
        }

        [Function("UpdateAppointmentStatus")]
        public async Task<HttpResponseData> UpdateAppointmentStatus([HttpTrigger(AuthorizationLevel.Anonymous, "put")] HttpRequestData req)
        {
            _logger.LogInformation("UpdateAppointmentStatus function processed a request.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var request = JsonSerializer.Deserialize<UpdateAppointmentStatusRequest>(requestBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (request == null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("Invalid request body");
                    return response;
                }

                var appointment = await _appointmentService.UpdateAppointmentStatusAsync(
                    request.AppointmentId,
                    request.AdminId,
                    request.Status
                );

                if (appointment == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    await response.WriteStringAsync("Cita no encontrada o sin permisos");
                    return response;
                }

                response.Headers.Add("Content-Type", "application/json; charset=utf-8");

                var result = new
                {
                    id = appointment.Id,
                    status = appointment.Status,
                    updatedAt = appointment.UpdatedAt
                };

                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating appointment status");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync("Error interno del servidor");
                return response;
            }
        }

        [Function("GetAvailableSlots")]
        public async Task<HttpResponseData> GetAvailableSlots([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("GetAvailableSlots function processed a request.");

            try
            {
                var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
                var serviceIdStr = query["serviceId"];
                var dateStr = query["date"];

                _logger.LogInformation($"Received parameters: serviceId={serviceIdStr}, date={dateStr}");

                if (string.IsNullOrEmpty(serviceIdStr) || !Guid.TryParse(serviceIdStr, out var serviceId) ||
                    string.IsNullOrEmpty(dateStr) || !DateTime.TryParse(dateStr, out var date))
                {
                    _logger.LogWarning($"Invalid parameters: serviceId={serviceIdStr}, date={dateStr}");
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    // Agregar headers CORS
                    badResponse.Headers.Add("Access-Control-Allow-Origin", "*");
                    badResponse.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
                    badResponse.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");
                    await badResponse.WriteStringAsync("ServiceId y date son requeridos");
                    return badResponse;
                }

                _logger.LogInformation($"Parsed parameters: serviceId={serviceId}, date={date:yyyy-MM-dd}");

                var availableSlots = await _appointmentService.GetAvailableSlotsAsync(serviceId, date);

                _logger.LogInformation($"Found {availableSlots.Count} available slots");

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");
                // Agregar headers CORS
                response.Headers.Add("Access-Control-Allow-Origin", "*");
                response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
                response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");

                await response.WriteStringAsync(JsonSerializer.Serialize(availableSlots));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available slots");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                // Agregar headers CORS
                response.Headers.Add("Access-Control-Allow-Origin", "*");
                response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
                response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");
                await response.WriteStringAsync("Error interno del servidor");
                return response;
            }
        }
    }

    // DTOs para las requests
    public class CreateAppointmentRequest
    {
        public Guid UserId { get; set; }
        public Guid ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateAppointmentStatusRequest
    {
        public Guid AppointmentId { get; set; }
        public Guid AdminId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
