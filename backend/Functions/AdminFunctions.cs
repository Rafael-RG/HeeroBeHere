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
    public class AdminFunctions
    {
        private readonly ILogger _logger;
        private readonly AdminService _adminService;

        public AdminFunctions(ILoggerFactory loggerFactory, AdminService adminService)
        {
            _logger = loggerFactory.CreateLogger<AdminFunctions>();
            _adminService = adminService;
        }

        [Function("CreateService")]
        public async Task<HttpResponseData> CreateService([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
        {
            _logger.LogInformation("CreateService function processed a request.");

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var request = JsonSerializer.Deserialize<CreateServiceRequest>(requestBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (request == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid request body");
                    return badResponse;
                }

                var duration = TimeSpan.FromMinutes(request.DurationMinutes);
                var service = await _adminService.CreateServiceAsync(
                    request.AdminId, 
                    request.Name, 
                    request.Description, 
                    request.Price, 
                    duration);

                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");
                
                var result = new
                {
                    id = service.Id,
                    name = service.Name,
                    description = service.Description,
                    price = service.Price,
                    durationMinutes = service.Duration.TotalMinutes,
                    isActive = service.IsActive,
                    createdAt = service.CreatedAt
                };

                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                return response;
            }
            catch (UnauthorizedAccessException ex)
            {
                var response = req.CreateResponse(HttpStatusCode.Forbidden);
                await response.WriteStringAsync(ex.Message);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error");
                return response;
            }
        }

        [Function("GetAdminServices")]
        public async Task<HttpResponseData> GetAdminServices([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("GetAdminServices function processed a request.");

            try
            {
                var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
                var adminIdStr = query["adminId"];

                if (string.IsNullOrEmpty(adminIdStr) || !Guid.TryParse(adminIdStr, out var adminId))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("AdminId is required");
                    return badResponse;
                }

                var services = await _adminService.GetAdminServicesAsync(adminId);

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");

                var result = services.Select(s => new
                {
                    id = s.Id,
                    name = s.Name,
                    description = s.Description,
                    price = s.Price,
                    durationMinutes = s.Duration.TotalMinutes,
                    isActive = s.IsActive,
                    createdAt = s.CreatedAt
                });

                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin services");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error");
                return response;
            }
        }

        [Function("GetAllServices")]
        public async Task<HttpResponseData> GetAllServices([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("GetAllServices function processed a request.");

            try
            {
                var services = await _adminService.GetAllActiveServicesAsync();

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");
                
                // Add CORS headers
                response.Headers.Add("Access-Control-Allow-Origin", "*");
                response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
                response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");

                var result = services.Select(s => new
                {
                    id = s.Id,
                    name = s.Name,
                    description = s.Description,
                    price = s.Price,
                    duration = (int)s.Duration.TotalMinutes,
                    isActive = s.IsActive,
                    createdByUserId = s.CreatedByUserId,
                    createdAt = s.CreatedAt,
                    category = s.Category,
                    serviceType = s.ServiceType
                });

                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all services");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error");
                return response;
            }
        }

        [Function("UpdateService")]
        public async Task<HttpResponseData> UpdateService([HttpTrigger(AuthorizationLevel.Anonymous, "put")] HttpRequestData req)
        {
            _logger.LogInformation("UpdateService function processed a request.");

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var request = JsonSerializer.Deserialize<UpdateServiceRequest>(requestBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (request == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid request body");
                    return badResponse;
                }

                var duration = TimeSpan.FromMinutes(request.DurationMinutes);
                var service = await _adminService.UpdateServiceAsync(
                    request.AdminId,
                    request.ServiceId,
                    request.Name,
                    request.Description,
                    request.Price,
                    duration);

                if (service == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Service not found or unauthorized");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");

                var result = new
                {
                    id = service.Id,
                    name = service.Name,
                    description = service.Description,
                    price = service.Price,
                    durationMinutes = service.Duration.TotalMinutes,
                    isActive = service.IsActive,
                    createdAt = service.CreatedAt
                };

                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error");
                return response;
            }
        }

        [Function("DeleteService")]
        public async Task<HttpResponseData> DeleteService([HttpTrigger(AuthorizationLevel.Anonymous, "delete")] HttpRequestData req)
        {
            _logger.LogInformation("DeleteService function processed a request.");

            try
            {
                var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
                var adminIdStr = query["adminId"];
                var serviceIdStr = query["serviceId"];

                if (string.IsNullOrEmpty(adminIdStr) || !Guid.TryParse(adminIdStr, out var adminId) ||
                    string.IsNullOrEmpty(serviceIdStr) || !Guid.TryParse(serviceIdStr, out var serviceId))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("AdminId and ServiceId are required");
                    return badResponse;
                }

                var success = await _adminService.DeleteServiceAsync(adminId, serviceId);

                if (!success)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Service not found or unauthorized");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("Service deleted successfully");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting service");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error");
                return response;
            }
        }

        [Function("GetAdminStats")]
        public async Task<HttpResponseData> GetAdminStats([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("GetAdminStats function processed a request.");

            try
            {
                var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
                var adminIdStr = query["adminId"];

                if (string.IsNullOrEmpty(adminIdStr) || !Guid.TryParse(adminIdStr, out var adminId))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("AdminId is required");
                    return badResponse;
                }

                var stats = await _adminService.GetAdminStatsAsync(adminId);

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");

                await response.WriteStringAsync(JsonSerializer.Serialize(stats));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin stats");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteStringAsync("Internal server error");
                return response;
            }
        }
    }

    // DTOs para las requests
    public class CreateServiceRequest
    {
        public Guid AdminId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
    }

    public class UpdateServiceRequest
    {
        public Guid AdminId { get; set; }
        public Guid ServiceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
    }
}
