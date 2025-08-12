using System;

namespace subscription_booking_app.backend.Models
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = string.Empty; // e.g., Confirmed, Completed, Cancelled, Pending
        public string Notes { get; set; } = string.Empty; // Optional notes for the appointment
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Empleado asignado
        public Guid? AssignedEmployeeId { get; set; } = null; // Empleado que atenderá la cita
        public string? CustomerPreferredEmployee { get; set; } = string.Empty; // Preferencia del cliente
        public string? EmployeeNotes { get; set; } = string.Empty; // Notas del empleado

        // Navigation properties
        public User User { get; set; } = null!;
        public Service Service { get; set; } = null!;
        public User? AssignedEmployee { get; set; }
    }
}