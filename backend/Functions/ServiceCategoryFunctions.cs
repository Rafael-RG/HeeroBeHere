using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace subscription_booking_app.backend.Functions
{
    public class ServiceCategoryFunctions
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ServiceCategoryFunctions> _logger;

        public ServiceCategoryFunctions(AppDbContext context, ILogger<ServiceCategoryFunctions> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Function("GetServiceCategories")]
        public async Task<HttpResponseData> GetServiceCategories(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "service-categories/{businessId}")] HttpRequestData req,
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

                var categories = await _context.ServiceCategories
                    .Where(sc => sc.BusinessProfileId == businessGuid && sc.IsActive)
                    .OrderBy(sc => sc.DisplayOrder)
                    .ThenBy(sc => sc.Name)
                    .ToListAsync();
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(categories));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting service categories");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("CreateServiceCategory")]
        public async Task<HttpResponseData> CreateServiceCategory(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "service-categories")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var category = JsonSerializer.Deserialize<ServiceCategory>(requestBody);

                if (category == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid service category data");
                    return badResponse;
                }

                category.Id = Guid.NewGuid();
                category.CreatedAt = DateTime.UtcNow;

                _context.ServiceCategories.Add(category);
                await _context.SaveChangesAsync();
                
                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(category));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service category");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdateServiceCategory")]
        public async Task<HttpResponseData> UpdateServiceCategory(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "service-categories/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var categoryGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid category ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var categoryUpdate = JsonSerializer.Deserialize<ServiceCategory>(requestBody);

                if (categoryUpdate == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid service category data");
                    return badResponse;
                }

                var existingCategory = await _context.ServiceCategories.FindAsync(categoryGuid);
                if (existingCategory == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Service category not found");
                    return notFoundResponse;
                }

                existingCategory.Name = categoryUpdate.Name;
                existingCategory.Description = categoryUpdate.Description;
                existingCategory.IconUrl = categoryUpdate.IconUrl;
                existingCategory.Color = categoryUpdate.Color;
                existingCategory.DisplayOrder = categoryUpdate.DisplayOrder;
                existingCategory.IsActive = categoryUpdate.IsActive;

                await _context.SaveChangesAsync();

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(existingCategory));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service category");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("DeleteServiceCategory")]
        public async Task<HttpResponseData> DeleteServiceCategory(
            [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "service-categories/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var categoryGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid category ID format");
                    return badResponse;
                }

                var category = await _context.ServiceCategories.FindAsync(categoryGuid);
                if (category == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Service category not found");
                    return notFoundResponse;
                }

                _context.ServiceCategories.Remove(category);
                await _context.SaveChangesAsync();

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting service category");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetServiceTypes")]
        public async Task<HttpResponseData> GetServiceTypes(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "service-types")] HttpRequestData req)
        {
            try
            {
                var serviceTypes = await _context.ServiceTypes
                    .Where(st => st.IsActive)
                    .OrderBy(st => st.Name)
                    .ToListAsync();
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(serviceTypes));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting service types");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("CreateServiceType")]
        public async Task<HttpResponseData> CreateServiceType(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "service-types")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var serviceType = JsonSerializer.Deserialize<ServiceType>(requestBody);

                if (serviceType == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid service type data");
                    return badResponse;
                }

                serviceType.Id = Guid.NewGuid();
                serviceType.CreatedAt = DateTime.UtcNow;

                _context.ServiceTypes.Add(serviceType);
                await _context.SaveChangesAsync();
                
                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(serviceType));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service type");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdateServiceType")]
        public async Task<HttpResponseData> UpdateServiceType(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "service-types/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var serviceTypeGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid service type ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var serviceTypeUpdate = JsonSerializer.Deserialize<ServiceType>(requestBody);

                if (serviceTypeUpdate == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid service type data");
                    return badResponse;
                }

                var existingServiceType = await _context.ServiceTypes.FindAsync(serviceTypeGuid);
                if (existingServiceType == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Service type not found");
                    return notFoundResponse;
                }

                existingServiceType.Name = serviceTypeUpdate.Name;
                existingServiceType.Description = serviceTypeUpdate.Description;
                existingServiceType.IconUrl = serviceTypeUpdate.IconUrl;
                existingServiceType.Color = serviceTypeUpdate.Color;
                existingServiceType.IsActive = serviceTypeUpdate.IsActive;
                existingServiceType.RequiresLicense = serviceTypeUpdate.RequiresLicense;
                existingServiceType.AllowsOnlineBooking = serviceTypeUpdate.AllowsOnlineBooking;
                existingServiceType.RequiresIdentification = serviceTypeUpdate.RequiresIdentification;
                existingServiceType.DefaultSessionDurationMinutes = serviceTypeUpdate.DefaultSessionDurationMinutes;

                await _context.SaveChangesAsync();

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(existingServiceType));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service type");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetServicesByCategory")]
        public async Task<HttpResponseData> GetServicesByCategory(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "services/category/{categoryName}")] HttpRequestData req,
            string categoryName)
        {
            try
            {
                var services = await _context.Services
                    .Include(s => s.CreatedByUser)
                    .Where(s => s.Category == categoryName && s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(services));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting services by category");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetServicesByType")]
        public async Task<HttpResponseData> GetServicesByType(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "services/type/{serviceType}")] HttpRequestData req,
            string serviceType)
        {
            try
            {
                var services = await _context.Services
                    .Include(s => s.CreatedByUser)
                    .Where(s => s.ServiceType == serviceType && s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(services));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting services by type");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }
    }
}
