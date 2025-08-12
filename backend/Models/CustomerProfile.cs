using System;
using System.Collections.Generic;

namespace subscription_booking_app.backend.Models
{
    public class CustomerProfile
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid BusinessId { get; set; } // A qué negocio pertenece este perfil
        
        // Información personal adicional
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty; // Notas del profesional sobre el cliente
        
        // Preferencias del cliente
        public string PreferredContactMethod { get; set; } = "Email"; // Email, WhatsApp, SMS
        public bool AllowMarketing { get; set; } = false;
        public string PreferredTimeSlots { get; set; } = string.Empty; // "morning,afternoon,evening"
        
        // Estadísticas
        public int TotalAppointments { get; set; } = 0;
        public int CompletedAppointments { get; set; } = 0;
        public int CancelledAppointments { get; set; } = 0;
        public int NoShowAppointments { get; set; } = 0;
        public DateTime? LastAppointmentDate { get; set; }
        public DateTime? NextAppointmentDate { get; set; }
        public decimal TotalSpent { get; set; } = 0;
        
        // Estado del cliente
        public string Status { get; set; } = "Active"; // Active, Inactive, Blocked
        public string CustomerSegment { get; set; } = "Regular"; // VIP, Regular, New, Inactive
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public BusinessProfile Business { get; set; } = null!;
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
