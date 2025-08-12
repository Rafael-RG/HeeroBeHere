using System;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json;
using System.Linq;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using subscription_booking_app.backend.Models;
using subscription_booking_app.backend.Services;

namespace subscription_booking_app.backend.Functions
{
    public class AuthFunctions
    {
        private readonly ILogger<AuthFunctions> _logger;
        private readonly AuthService _authService;

        public AuthFunctions(ILogger<AuthFunctions> logger, AuthService authService)
        {
            _logger = logger;
            _authService = authService;
        }

        private void AddCorsHeaders(HttpResponseData response)
        {
            response.Headers.Add("Access-Control-Allow-Origin", "*");
            response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
            response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization");
        }

        [Function("Options")]
        public HttpResponseData Options(
            [HttpTrigger(AuthorizationLevel.Anonymous, "options", Route = "{*path}")] HttpRequestData req)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);
            return response;
        }

        [Function("RegisterUser")]
        public async Task<HttpResponseData> RegisterUser(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "auth/register")] HttpRequestData req)
        {
            _logger.LogInformation("Registering a new user.");

            var response = req.CreateResponse(HttpStatusCode.OK);

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var user = JsonSerializer.Deserialize<User>(requestBody);

                if (user == null || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("Invalid user data.");
                    return response;
                }

                // Asegurar que el registro normal no cree administradores
                user.IsAdmin = false;

                var result = await _authService.RegisterUserAsync(user);
                if (result)
                {
                    var successResponse = new { 
                        Message = "User registered successfully.",
                        UserType = "Customer"
                    };
                    response.Headers.Add("Content-Type", "application/json");
                    await response.WriteStringAsync(JsonSerializer.Serialize(successResponse));
                    return response;
                }

                response.StatusCode = HttpStatusCode.BadRequest;
                await response.WriteStringAsync("User registration failed. Email may already exist.");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering user");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        [Function("RegisterAdmin")]
        public async Task<HttpResponseData> RegisterAdmin(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "auth/register-admin")] HttpRequestData req)
        {
            _logger.LogInformation("Registering a new admin user.");

            var response = req.CreateResponse(HttpStatusCode.OK);

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var admin = JsonSerializer.Deserialize<User>(requestBody);

                if (admin == null || string.IsNullOrEmpty(admin.Email) || string.IsNullOrEmpty(admin.Password))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("Invalid admin data.");
                    return response;
                }

                var result = await _authService.RegisterAdminAsync(admin);
                if (result)
                {
                    var successResponse = new { 
                        Message = "Admin registered successfully.",
                        UserType = "Administrator"
                    };
                    response.Headers.Add("Content-Type", "application/json");
                    await response.WriteStringAsync(JsonSerializer.Serialize(successResponse));
                    return response;
                }

                response.StatusCode = HttpStatusCode.BadRequest;
                await response.WriteStringAsync("Admin registration failed. Email may already exist.");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering admin");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        [Function("LoginUser")]
        public async Task<HttpResponseData> LoginUser(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "auth/login")] HttpRequestData req)
        {
            _logger.LogInformation("User login attempt.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                _logger.LogInformation($"Request body: {requestBody}");
                
                string email = "";
                string password = "";
                
                // Intentar parsing con LoginModel primero
                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    
                    var loginData = JsonSerializer.Deserialize<LoginModel>(requestBody, options);
                    _logger.LogInformation($"Parsed with LoginModel - Email: {loginData?.Email}, Password: {(string.IsNullOrEmpty(loginData?.Password) ? "Empty" : "Provided")}");
                    
                    if (loginData != null && !string.IsNullOrEmpty(loginData.Email) && !string.IsNullOrEmpty(loginData.Password))
                    {
                        email = loginData.Email;
                        password = loginData.Password;
                    }
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning($"LoginModel parsing failed: {ex.Message}");
                }
                
                // Si LoginModel falló, intentar parsing manual
                if (string.IsNullOrEmpty(email))
                {
                    try
                    {
                        using (JsonDocument document = JsonDocument.Parse(requestBody))
                        {
                            var root = document.RootElement;
                            email = root.GetProperty("email").GetString() ?? "";
                            password = root.GetProperty("password").GetString() ?? "";
                            
                            _logger.LogInformation($"Manual parsing - Email: {email}, Password: {(string.IsNullOrEmpty(password) ? "Empty" : "Provided")}");
                        }
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError($"Manual JSON parsing error: {ex.Message}");
                        response.StatusCode = HttpStatusCode.BadRequest;
                        await response.WriteStringAsync("Invalid JSON format.");
                        return response;
                    }
                }
                
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync("Invalid login data.");
                    return response;
                }

                var loginResult = await _authService.LoginUserAsync(email, password);
                if (loginResult != null)
                {
                    var successResponse = new { 
                        Message = "Login successful.",
                        User = new {
                            Id = loginResult.UserId,
                            Email = loginResult.Email,
                            Name = loginResult.Username,
                            IsAdmin = loginResult.IsAdmin,
                            UserType = loginResult.UserType
                        },
                        Token = loginResult.Token
                    };
                    response.Headers.Add("Content-Type", "application/json");
                    await response.WriteStringAsync(JsonSerializer.Serialize(successResponse));
                    return response;
                }

                response.StatusCode = HttpStatusCode.Unauthorized;
                await response.WriteStringAsync("Invalid credentials.");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        [Function("LogoutUser")]
        public async Task<HttpResponseData> LogoutUser(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "auth/logout")] HttpRequestData req)
        {
            _logger.LogInformation("User logout attempt.");

            var response = req.CreateResponse(HttpStatusCode.OK);

            try
            {
                // En una implementación real con JWT, aquí invalidarías el token
                // Por ahora, simplemente confirmamos el logout
                var result = new { Message = "Logout successful" };
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }

        [Function("GetUserProfile")]
        public async Task<HttpResponseData> GetUserProfile(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "auth/profile")] HttpRequestData req)
        {
            _logger.LogInformation("Getting user profile.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            AddCorsHeaders(response);

            try
            {
                // Obtener el token del header Authorization
                if (!req.Headers.TryGetValues("Authorization", out var authValues))
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync("Authorization header required.");
                    return response;
                }

                var authHeader = authValues.FirstOrDefault();
                if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync("Invalid authorization header format.");
                    return response;
                }

                var token = authHeader.Substring("Bearer ".Length);
                var userProfile = await _authService.GetUserProfileAsync(token);
                
                if (userProfile != null)
                {
                    response.Headers.Add("Content-Type", "application/json");
                    await response.WriteStringAsync(JsonSerializer.Serialize(userProfile));
                    return response;
                }

                response.StatusCode = HttpStatusCode.Unauthorized;
                await response.WriteStringAsync("Invalid token.");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync("Internal server error.");
                return response;
            }
        }
    }

    public class LoginModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UserProfileResponse
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}