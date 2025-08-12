using System;
using System.Threading.Tasks;
using subscription_booking_app.backend.Models;
using subscription_booking_app.backend.Data;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace subscription_booking_app.backend.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public AuthService() // Constructor sin parámetros para compatibilidad temporal
        {
        }

        public async Task<bool> RegisterUserAsync(User user)
        {
            try
            {
                if (_context == null) 
                {
                    // Fallback para pruebas sin DB
                    user.Id = Guid.NewGuid();
                    user.CreatedAt = DateTime.UtcNow;
                    user.TrialEndDate = DateTime.UtcNow.AddDays(7);
                    user.IsActive = true;
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
                    return await Task.FromResult(true);
                }

                // Verificar si el usuario ya existe
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == user.Email);
                    
                if (existingUser != null)
                {
                    return false; // Usuario ya existe
                }

                // Hash de la contraseña
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
                user.Id = Guid.NewGuid();
                user.CreatedAt = DateTime.UtcNow;
                user.IsActive = true;
                
                // Si no se especifica, por defecto no es administrador
                // Los administradores deben ser creados explícitamente con IsAdmin = true
                if (!user.IsAdmin)
                {
                    // Configurar período de prueba gratuito para clientes (7 días)
                    user.TrialEndDate = DateTime.UtcNow.AddDays(7);
                }

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> RegisterAdminAsync(User admin)
        {
            try
            {
                admin.IsAdmin = true;
                return await RegisterUserAsync(admin);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> RegisterEmployeeAsync(User employee, Guid businessId, Guid adminId)
        {
            try
            {
                if (_context == null) return false;

                // Verificar que el admin sea propietario del negocio
                var business = await _context.BusinessProfiles
                    .FirstOrDefaultAsync(b => b.Id == businessId && b.AdminId == adminId);
                    
                if (business == null)
                {
                    return false; // Admin no es propietario del negocio
                }

                // Configurar empleado
                employee.IsEmployee = true;
                employee.BusinessId = businessId;
                employee.IsAdmin = false;
                
                // Establecer permisos por defecto si no se especifican
                if (!employee.CanManageAppointments && !employee.CanViewReports && !employee.CanManageServices)
                {
                    employee.CanManageAppointments = true; // Permiso básico para empleados
                }

                return await RegisterUserAsync(employee);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<LoginResponse> LoginUserAsync(string email, string password)
        {
            try
            {
                if (_context == null)
                {
                    // Fallback para pruebas sin DB
                    if (email == "admin@test.com" && password == "admin123")
                    {
                        return await Task.FromResult(new LoginResponse
                        {
                            Token = "mock-jwt-token-admin",
                            UserId = Guid.NewGuid(),
                            Email = email,
                            Username = "Admin Demo",
                            IsAdmin = true,
                            UserType = "Administrator"
                        });
                    }
                    if (email == "user@test.com" && password == "user123")
                    {
                        return await Task.FromResult(new LoginResponse
                        {
                            Token = "mock-jwt-token-user",
                            UserId = Guid.NewGuid(),
                            Email = email,
                            Username = "User Demo",
                            IsAdmin = false,
                            UserType = "Customer"
                        });
                    }
                    return null;
                }

                var user = await _context.Users
                    .Include(u => u.Business)
                    .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
                    
                if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    return null;
                }

                // Generar token simple (en producción usar JWT)
                var token = GenerateSimpleToken(user);
                
                // Determinar tipo de usuario
                string userType = "Customer";
                if (user.IsAdmin)
                {
                    userType = "Administrator";
                }
                else if (user.IsEmployee)
                {
                    userType = "Employee";
                }
                
                return new LoginResponse
                {
                    Token = token,
                    UserId = user.Id,
                    Email = user.Email,
                    Username = user.Username,
                    IsAdmin = user.IsAdmin,
                    UserType = userType,
                    IsEmployee = user.IsEmployee,
                    BusinessId = user.BusinessId,
                    FullName = user.FullName,
                    EmployeeRole = user.EmployeeRole,
                    CanManageAppointments = user.CanManageAppointments,
                    CanViewReports = user.CanViewReports,
                    CanManageServices = user.CanManageServices
                };
            }
            catch
            {
                return null;
            }
        }

        private string GenerateSimpleToken(User user)
        {
            // Esta es una implementación simple. En producción deberías usar JWT
            return $"{user.Id}:{user.Email}:{DateTime.UtcNow.Ticks}";
        }

        public async Task<UserProfileResponse> GetUserProfileAsync(string token)
        {
            try
            {
                if (_context == null)
                {
                    // Fallback para pruebas sin DB
                    if (token.Contains("admin"))
                    {
                        return await Task.FromResult(new UserProfileResponse
                        {
                            Id = Guid.NewGuid(),
                            Username = "Admin Demo",
                            Email = "admin@test.com",
                            IsAdmin = true,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow.AddDays(-30)
                        });
                    }
                    return await Task.FromResult(new UserProfileResponse
                    {
                        Id = Guid.NewGuid(),
                        Username = "User Demo",
                        Email = "user@test.com",
                        IsAdmin = false,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-15)
                    });
                }

                // Extraer ID del usuario del token
                var tokenParts = token.Split(':');
                if (tokenParts.Length < 2 || !Guid.TryParse(tokenParts[0], out var userId))
                {
                    return null;
                }

                var user = await _context.Users
                    .Include(u => u.Business)
                    .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

                if (user == null)
                {
                    return null;
                }

                return new UserProfileResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    IsAdmin = user.IsAdmin,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    IsEmployee = user.IsEmployee,
                    BusinessId = user.BusinessId,
                    FullName = user.FullName,
                    EmployeeRole = user.EmployeeRole,
                    CanManageAppointments = user.CanManageAppointments,
                    CanViewReports = user.CanViewReports,
                    CanManageServices = user.CanManageServices,
                    Specializations = user.Specializations
                };
            }
            catch
            {
                return null;
            }
        }
    }

    public class UserProfileResponse
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // Employee properties
        public bool IsEmployee { get; set; }
        public Guid? BusinessId { get; set; }
        public string? FullName { get; set; }
        public string? EmployeeRole { get; set; }
        public bool CanManageAppointments { get; set; }
        public bool CanViewReports { get; set; }
        public bool CanManageServices { get; set; }
        public string? Specializations { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public string UserType { get; set; } = string.Empty;
        
        // Employee properties
        public bool IsEmployee { get; set; }
        public Guid? BusinessId { get; set; }
        public string? FullName { get; set; }
        public string? EmployeeRole { get; set; }
        public bool CanManageAppointments { get; set; }
        public bool CanViewReports { get; set; }
        public bool CanManageServices { get; set; }
    }
}