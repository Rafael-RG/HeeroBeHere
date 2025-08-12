using System;
using System.Collections.Generic;

namespace subscription_booking_app.backend.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // For registration
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? TrialEndDate { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }
        
        // Propiedades para empleados
        public bool IsEmployee { get; set; } = false;
        public Guid? BusinessId { get; set; } = null; // Negocio al que pertenece el empleado
        public string? EmployeeRole { get; set; } = null; // "Barbero", "Estilista", "Masajista", etc.
        public string? FullName { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public string? Avatar { get; set; } = string.Empty; // URL de la foto del empleado
        public bool CanManageAppointments { get; set; } = true; // Puede gestionar sus propias citas
        public bool CanViewReports { get; set; } = false; // Puede ver reportes del negocio
        public bool CanManageServices { get; set; } = false; // Puede gestionar servicios
        public string? Specializations { get; set; } = string.Empty; // Especializaciones del empleado
        public decimal? CommissionPercentage { get; set; } = null; // Porcentaje de comisión
        
        // Navigation properties
        public BusinessProfile? Business { get; set; }
        public ICollection<Appointment> AssignedAppointments { get; set; } = new List<Appointment>();
    }
}