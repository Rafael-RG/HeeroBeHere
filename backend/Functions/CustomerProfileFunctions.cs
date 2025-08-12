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
    public class CustomerProfileFunctions
    {
        private readonly AppDbContext _context;
        private readonly CustomerProfileService _customerProfileService;
        private readonly ILogger<CustomerProfileFunctions> _logger;

        public CustomerProfileFunctions(AppDbContext context, ILogger<CustomerProfileFunctions> logger)
        {
            _context = context;
            _customerProfileService = new CustomerProfileService(context);
            _logger = logger;
        }

        [Function("GetCustomerProfile")]
        public async Task<HttpResponseData> GetCustomerProfile(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "customer-profile/{userId}/{businessId}")] HttpRequestData req,
            string userId, string businessId)
        {
            try
            {
                if (!Guid.TryParse(userId, out var userGuid) || !Guid.TryParse(businessId, out var businessGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid ID format");
                    return badResponse;
                }

                var customerProfile = await _customerProfileService.GetCustomerProfileAsync(userGuid, businessGuid);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                
                if (customerProfile == null)
                {
                    await response.WriteStringAsync("null");
                }
                else
                {
                    await response.WriteStringAsync(JsonSerializer.Serialize(customerProfile));
                }
                
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer profile");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetCustomerProfileById")]
        public async Task<HttpResponseData> GetCustomerProfileById(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "customer-profile/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var customerGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid customer profile ID format");
                    return badResponse;
                }

                var customerProfile = await _customerProfileService.GetCustomerProfileByIdAsync(customerGuid);
                
                if (customerProfile == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Customer profile not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(customerProfile));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer profile by ID");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetCustomersByBusiness")]
        public async Task<HttpResponseData> GetCustomersByBusiness(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "customers/business/{businessId}")] HttpRequestData req,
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

                var customers = await _customerProfileService.GetCustomersByBusinessAsync(businessGuid);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(customers));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customers by business");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("CreateOrUpdateCustomerProfile")]
        public async Task<HttpResponseData> CreateOrUpdateCustomerProfile(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "customer-profile")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var customerData = JsonSerializer.Deserialize<CustomerProfileRequest>(requestBody);

                if (customerData == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid customer profile data");
                    return badResponse;
                }

                var customerProfile = new CustomerProfile
                {
                    FirstName = customerData.FirstName,
                    LastName = customerData.LastName,
                    DateOfBirth = customerData.DateOfBirth,
                    Phone = customerData.Phone,
                    Address = customerData.Address,
                    Notes = customerData.Notes,
                    PreferredContactMethod = customerData.PreferredContactMethod,
                    AllowMarketing = customerData.AllowMarketing,
                    PreferredTimeSlots = customerData.PreferredTimeSlots
                };

                var result = await _customerProfileService.CreateOrUpdateCustomerProfileAsync(
                    customerData.UserId, customerData.BusinessId, customerProfile);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating/updating customer profile");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdateCustomerStats")]
        public async Task<HttpResponseData> UpdateCustomerStats(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "customer-profile/{id}/stats")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var customerGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid customer profile ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var statsUpdate = JsonSerializer.Deserialize<CustomerStatsUpdate>(requestBody);

                if (statsUpdate == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid stats update data");
                    return badResponse;
                }

                var updated = await _customerProfileService.UpdateCustomerStatsAsync(customerGuid, statsUpdate.AppointmentStatus);

                if (!updated)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Customer profile not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer stats");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdateCustomerSpent")]
        public async Task<HttpResponseData> UpdateCustomerSpent(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "customer-profile/{id}/spent")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var customerGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid customer profile ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var spentUpdate = JsonSerializer.Deserialize<CustomerSpentUpdate>(requestBody);

                if (spentUpdate == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid spent update data");
                    return badResponse;
                }

                var updated = await _customerProfileService.UpdateCustomerSpentAsync(customerGuid, spentUpdate.Amount);

                if (!updated)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Customer profile not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer spent");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("SearchCustomers")]
        public async Task<HttpResponseData> SearchCustomers(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "customers/search/{businessId}")] HttpRequestData req,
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

                var query = req.Query["q"];
                if (string.IsNullOrEmpty(query))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Search query parameter 'q' is required");
                    return badResponse;
                }

                var customers = await _customerProfileService.SearchCustomersAsync(businessGuid, query);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(customers));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching customers");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetTopCustomers")]
        public async Task<HttpResponseData> GetTopCustomers(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "customers/top/{businessId}")] HttpRequestData req,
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

                var limitStr = req.Query["limit"];
                var limit = 10; // default
                if (!string.IsNullOrEmpty(limitStr) && int.TryParse(limitStr, out var parsedLimit))
                {
                    limit = parsedLimit;
                }

                var customers = await _customerProfileService.GetTopCustomersAsync(businessGuid, limit);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(customers));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting top customers");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetCustomerSegmentStats")]
        public async Task<HttpResponseData> GetCustomerSegmentStats(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "customers/stats/{businessId}")] HttpRequestData req,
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

                var stats = await _customerProfileService.GetCustomerSegmentStatsAsync(businessGuid);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(stats));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer segment stats");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }
    }

    // DTOs para las requests
    public class CustomerProfileRequest
    {
        public Guid UserId { get; set; }
        public Guid BusinessId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string PreferredContactMethod { get; set; } = "Email";
        public bool AllowMarketing { get; set; } = false;
        public string PreferredTimeSlots { get; set; } = string.Empty;
    }

    public class CustomerStatsUpdate
    {
        public string AppointmentStatus { get; set; } = string.Empty;
    }

    public class CustomerSpentUpdate
    {
        public decimal Amount { get; set; }
    }
}
