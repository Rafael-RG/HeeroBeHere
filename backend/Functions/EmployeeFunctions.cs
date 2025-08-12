using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using subscription_booking_app.backend.Models;
using subscription_booking_app.backend.Services;
using subscription_booking_app.backend.Data;
using Microsoft.EntityFrameworkCore;

namespace subscription_booking_app.backend.Functions
{
    public class EmployeeFunctions
    {
        private readonly ILogger _logger;
        private readonly AppDbContext _context;
        private readonly EmployeeService _employeeService;
        private readonly AuthService _authService;

        public EmployeeFunctions(ILoggerFactory loggerFactory, AppDbContext context)
        {
            _logger = loggerFactory.CreateLogger<EmployeeFunctions>();
            _context = context;
            _employeeService = new EmployeeService(_context);
            _authService = new AuthService(_context);
        }

        [Function("RegisterEmployee")]
        public async Task<HttpResponseData> RegisterEmployee([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "employees/register")] HttpRequestData req)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var registerRequest = JsonSerializer.Deserialize<EmployeeRegisterRequest>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (registerRequest == null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Datos de registro inválidos" }));
                    return response;
                }

                // Verificar que el usuario que hace la petición es admin del negocio
                var adminToken = req.Headers.GetValues("Authorization")?.FirstOrDefault()?.Replace("Bearer ", "");
                if (string.IsNullOrEmpty(adminToken))
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Token de autorización requerido" }));
                    return response;
                }

                var adminProfile = await _authService.GetUserProfileAsync(adminToken);
                if (adminProfile == null || !adminProfile.IsAdmin)
                {
                    response.StatusCode = HttpStatusCode.Forbidden;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Solo administradores pueden registrar empleados" }));
                    return response;
                }

                // Crear empleado
                var employee = new User
                {
                    Username = registerRequest.Username,
                    Email = registerRequest.Email,
                    Password = registerRequest.Password,
                    FullName = registerRequest.FullName,
                    Phone = registerRequest.Phone,
                    EmployeeRole = registerRequest.EmployeeRole,
                    Specializations = registerRequest.Specializations,
                    CanManageAppointments = registerRequest.CanManageAppointments,
                    CanViewReports = registerRequest.CanViewReports,
                    CanManageServices = registerRequest.CanManageServices,
                    CommissionPercentage = registerRequest.CommissionPercentage
                };

                var success = await _authService.RegisterEmployeeAsync(employee, registerRequest.BusinessId, adminProfile.Id);

                if (success)
                {
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { 
                        message = "Empleado registrado exitosamente",
                        employeeId = employee.Id
                    }));
                }
                else
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Error al registrar empleado" }));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en RegisterEmployee");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Error interno del servidor" }));
            }

            return response;
        }

        [Function("GetBusinessEmployees")]
        public async Task<HttpResponseData> GetBusinessEmployees([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "businesses/{businessId}/employees")] HttpRequestData req, string businessId)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");

            try
            {
                if (!Guid.TryParse(businessId, out var businessGuid))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "ID de negocio inválido" }));
                    return response;
                }

                // Verificar autorización
                var token = req.Headers.GetValues("Authorization")?.FirstOrDefault()?.Replace("Bearer ", "");
                if (string.IsNullOrEmpty(token))
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Token de autorización requerido" }));
                    return response;
                }

                var userProfile = await _authService.GetUserProfileAsync(token);
                if (userProfile == null)
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Token inválido" }));
                    return response;
                }

                // Solo admins del negocio pueden ver todos los empleados
                if (!userProfile.IsAdmin && userProfile.BusinessId != businessGuid)
                {
                    response.StatusCode = HttpStatusCode.Forbidden;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "No autorizado para ver empleados de este negocio" }));
                    return response;
                }

                var employees = await _employeeService.GetBusinessEmployeesAsync(businessGuid);
                await response.WriteStringAsync(JsonSerializer.Serialize(employees));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en GetBusinessEmployees");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Error interno del servidor" }));
            }

            return response;
        }

        [Function("GetEmployeeAppointments")]
        public async Task<HttpResponseData> GetEmployeeAppointments([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "employees/{employeeId}/appointments")] HttpRequestData req, string employeeId)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");

            try
            {
                if (!Guid.TryParse(employeeId, out var employeeGuid))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "ID de empleado inválido" }));
                    return response;
                }

                // Verificar autorización
                var token = req.Headers.GetValues("Authorization")?.FirstOrDefault()?.Replace("Bearer ", "");
                if (string.IsNullOrEmpty(token))
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Token de autorización requerido" }));
                    return response;
                }

                var userProfile = await _authService.GetUserProfileAsync(token);
                if (userProfile == null)
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Token inválido" }));
                    return response;
                }

                // Solo el empleado mismo o admin pueden ver las citas
                if (!userProfile.IsAdmin && userProfile.Id != employeeGuid)
                {
                    response.StatusCode = HttpStatusCode.Forbidden;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "No autorizado para ver citas de este empleado" }));
                    return response;
                }

                // Parámetros opcionales de fecha
                DateTime? startDate = null;
                DateTime? endDate = null;

                if (req.Query["startDate"] != null && DateTime.TryParse(req.Query["startDate"], out var start))
                {
                    startDate = start;
                }

                if (req.Query["endDate"] != null && DateTime.TryParse(req.Query["endDate"], out var end))
                {
                    endDate = end;
                }

                var appointments = await _employeeService.GetEmployeeAppointmentsAsync(employeeGuid, startDate, endDate);
                await response.WriteStringAsync(JsonSerializer.Serialize(appointments));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en GetEmployeeAppointments");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Error interno del servidor" }));
            }

            return response;
        }

        [Function("AssignAppointmentToEmployee")]
        public async Task<HttpResponseData> AssignAppointmentToEmployee([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "appointments/{appointmentId}/assign-employee")] HttpRequestData req, string appointmentId)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");

            try
            {
                if (!Guid.TryParse(appointmentId, out var appointmentGuid))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "ID de cita inválido" }));
                    return response;
                }

                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var assignRequest = JsonSerializer.Deserialize<AssignEmployeeRequest>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (assignRequest == null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Datos de asignación inválidos" }));
                    return response;
                }

                // Verificar autorización
                var token = req.Headers.GetValues("Authorization")?.FirstOrDefault()?.Replace("Bearer ", "");
                if (string.IsNullOrEmpty(token))
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Token de autorización requerido" }));
                    return response;
                }

                var userProfile = await _authService.GetUserProfileAsync(token);
                if (userProfile == null)
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Token inválido" }));
                    return response;
                }

                var success = await _employeeService.AssignAppointmentToEmployeeAsync(appointmentGuid, assignRequest.EmployeeId, userProfile.Id);

                if (success)
                {
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Cita asignada exitosamente al empleado" }));
                }
                else
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Error al asignar cita al empleado" }));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en AssignAppointmentToEmployee");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Error interno del servidor" }));
            }

            return response;
        }

        [Function("UpdateEmployeeNotes")]
        public async Task<HttpResponseData> UpdateEmployeeNotes([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "appointments/{appointmentId}/employee-notes")] HttpRequestData req, string appointmentId)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");

            try
            {
                if (!Guid.TryParse(appointmentId, out var appointmentGuid))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "ID de cita inválido" }));
                    return response;
                }

                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var notesRequest = JsonSerializer.Deserialize<UpdateNotesRequest>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (notesRequest == null)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Datos de notas inválidos" }));
                    return response;
                }

                // Verificar autorización
                var token = req.Headers.GetValues("Authorization")?.FirstOrDefault()?.Replace("Bearer ", "");
                if (string.IsNullOrEmpty(token))
                {
                    response.StatusCode = HttpStatusCode.Unauthorized;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Token de autorización requerido" }));
                    return response;
                }

                var userProfile = await _authService.GetUserProfileAsync(token);
                if (userProfile == null || !userProfile.IsEmployee)
                {
                    response.StatusCode = HttpStatusCode.Forbidden;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Solo empleados pueden actualizar notas" }));
                    return response;
                }

                var success = await _employeeService.UpdateAppointmentEmployeeNotesAsync(appointmentGuid, userProfile.Id, notesRequest.Notes);

                if (success)
                {
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Notas actualizadas exitosamente" }));
                }
                else
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Error al actualizar notas o cita no asignada a este empleado" }));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en UpdateEmployeeNotes");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Error interno del servidor" }));
            }

            return response;
        }
    }

    // DTOs para las peticiones
    public class EmployeeRegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public Guid BusinessId { get; set; }
        public string? EmployeeRole { get; set; }
        public string? Specializations { get; set; }
        public bool CanManageAppointments { get; set; } = true;
        public bool CanViewReports { get; set; } = false;
        public bool CanManageServices { get; set; } = false;
        public decimal? CommissionPercentage { get; set; }
    }

    public class AssignEmployeeRequest
    {
        public Guid EmployeeId { get; set; }
    }

    public class UpdateNotesRequest
    {
        public string Notes { get; set; } = string.Empty;
    }
}
