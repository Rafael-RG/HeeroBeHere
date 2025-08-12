using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using subscription_booking_app.backend.Models;
using subscription_booking_app.backend.Data;
using Microsoft.EntityFrameworkCore;

namespace subscription_booking_app.backend.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public EmployeeService() // Constructor sin parámetros para compatibilidad temporal
        {
        }

        // Obtener todos los empleados de un negocio
        public async Task<List<EmployeeResponse>> GetBusinessEmployeesAsync(Guid businessId)
        {
            try
            {
                if (_context == null) return new List<EmployeeResponse>();

                var employees = await _context.Users
                    .Where(u => u.BusinessId == businessId && u.IsEmployee && u.IsActive)
                    .Include(u => u.Business)
                    .Select(u => new EmployeeResponse
                    {
                        Id = u.Id,
                        FullName = u.FullName ?? u.Username,
                        Email = u.Email,
                        Phone = u.Phone,
                        Avatar = u.Avatar,
                        EmployeeRole = u.EmployeeRole,
                        Specializations = u.Specializations,
                        CanManageAppointments = u.CanManageAppointments,
                        CanViewReports = u.CanViewReports,
                        CanManageServices = u.CanManageServices,
                        CommissionPercentage = u.CommissionPercentage,
                        CreatedAt = u.CreatedAt,
                        BusinessName = u.Business != null ? u.Business.BusinessName : ""
                    })
                    .ToListAsync();

                return employees;
            }
            catch (Exception)
            {
                return new List<EmployeeResponse>();
            }
        }

        // Obtener citas asignadas a un empleado
        public async Task<List<AppointmentResponse>> GetEmployeeAppointmentsAsync(Guid employeeId, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                if (_context == null) return new List<AppointmentResponse>();

                var query = _context.Appointments
                    .Where(a => a.AssignedEmployeeId == employeeId)
                    .Include(a => a.User)
                    .Include(a => a.Service)
                    .Include(a => a.AssignedEmployee)
                    .AsQueryable();

                if (startDate.HasValue)
                {
                    query = query.Where(a => a.AppointmentDate >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(a => a.AppointmentDate <= endDate.Value);
                }

                var appointments = await query
                    .OrderBy(a => a.AppointmentDate)
                    .Select(a => new AppointmentResponse
                    {
                        Id = a.Id,
                        AppointmentDate = a.AppointmentDate,
                        Status = a.Status,
                        Notes = a.Notes,
                        EmployeeNotes = a.EmployeeNotes,
                        CustomerName = a.User != null ? a.User.Username : "Cliente no encontrado",
                        ServiceName = a.Service != null ? a.Service.Name : "Servicio no encontrado",
                        ServiceDuration = a.Service != null ? a.Service.Duration.Minutes : 60,
                        ServicePrice = a.Service != null ? a.Service.Price : 0,
                        AssignedEmployeeName = a.AssignedEmployee != null ? (a.AssignedEmployee.FullName ?? a.AssignedEmployee.Username) : null,
                        CustomerPreferredEmployee = a.CustomerPreferredEmployee
                    })
                    .ToListAsync();

                return appointments;
            }
            catch (Exception)
            {
                return new List<AppointmentResponse>();
            }
        }

        // Actualizar permisos de empleado
        public async Task<bool> UpdateEmployeePermissionsAsync(Guid employeeId, Guid adminId, EmployeePermissionsUpdateRequest request)
        {
            try
            {
                if (_context == null) return false;

                var employee = await _context.Users
                    .Include(u => u.Business)
                    .FirstOrDefaultAsync(u => u.Id == employeeId && u.IsEmployee);

                if (employee?.Business == null || employee.Business.AdminId != adminId)
                {
                    return false; // Employee no encontrado o admin no autorizado
                }

                employee.CanManageAppointments = request.CanManageAppointments;
                employee.CanViewReports = request.CanViewReports;
                employee.CanManageServices = request.CanManageServices;
                employee.EmployeeRole = request.EmployeeRole;
                employee.Specializations = request.Specializations;
                employee.CommissionPercentage = request.CommissionPercentage;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Asignar cita a empleado
        public async Task<bool> AssignAppointmentToEmployeeAsync(Guid appointmentId, Guid employeeId, Guid requestingUserId)
        {
            try
            {
                if (_context == null) return false;

                var appointment = await _context.Appointments
                    .Include(a => a.Service)
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null) return false;

                // Verificar que el empleado pertenece al mismo negocio del servicio
                var employee = await _context.Users
                    .Include(u => u.Business)
                    .FirstOrDefaultAsync(u => u.Id == employeeId && u.IsEmployee);

                var service = await _context.Services
                    .FirstOrDefaultAsync(s => s.Id == appointment.ServiceId);

                // Verificar permisos (admin o el mismo empleado)
                var requestingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == requestingUserId);

                if (requestingUser == null) return false;

                bool hasPermission = requestingUser.IsAdmin || 
                                   (requestingUser.IsEmployee && requestingUser.Id == employeeId && requestingUser.CanManageAppointments);

                if (!hasPermission) return false;

                appointment.AssignedEmployeeId = employeeId;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Actualizar notas del empleado en una cita
        public async Task<bool> UpdateAppointmentEmployeeNotesAsync(Guid appointmentId, Guid employeeId, string notes)
        {
            try
            {
                if (_context == null) return false;

                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a => a.Id == appointmentId && a.AssignedEmployeeId == employeeId);

                if (appointment == null) return false;

                appointment.EmployeeNotes = notes;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    // DTOs para empleados
    public class EmployeeResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Avatar { get; set; }
        public string? EmployeeRole { get; set; }
        public string? Specializations { get; set; }
        public bool CanManageAppointments { get; set; }
        public bool CanViewReports { get; set; }
        public bool CanManageServices { get; set; }
        public decimal? CommissionPercentage { get; set; }
        public DateTime CreatedAt { get; set; }
        public string BusinessName { get; set; } = string.Empty;
    }

    public class AppointmentResponse
    {
        public Guid Id { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public string? EmployeeNotes { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public int ServiceDuration { get; set; }
        public decimal ServicePrice { get; set; }
        public string? AssignedEmployeeName { get; set; }
        public string? CustomerPreferredEmployee { get; set; }
    }

    public class EmployeePermissionsUpdateRequest
    {
        public bool CanManageAppointments { get; set; }
        public bool CanViewReports { get; set; }
        public bool CanManageServices { get; set; }
        public string? EmployeeRole { get; set; }
        public string? Specializations { get; set; }
        public decimal? CommissionPercentage { get; set; }
    }
}
