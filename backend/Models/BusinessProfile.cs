using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace subscription_booking_app.backend.Models
{
    public class BusinessProfile
    {
        public Guid Id { get; set; }
        public Guid AdminId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string BusinessType { get; set; } = string.Empty; // Salud, Belleza, Asesorias, etc.
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public string Logo { get; set; } = string.Empty; // URL del logo
        public string PrimaryColor { get; set; } = "#667eea"; // Color principal del negocio
        public string SecondaryColor { get; set; } = "#764ba2"; // Color secundario
        
        // Configuración de horarios
        public string WorkingDays { get; set; } = "1,2,3,4,5"; // Días de la semana (1=Lunes, 7=Domingo)
        public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0); // 9:00 AM
        public TimeSpan EndTime { get; set; } = new TimeSpan(18, 0, 0); // 6:00 PM
        public int SlotDurationMinutes { get; set; } = 60; // Duración de cada slot
        public int BreakTimeMinutes { get; set; } = 0; // Tiempo de descanso entre citas
        
        // Configuraciones del negocio
        public bool AllowOnlinePayments { get; set; } = false;
        public bool RequireAdvancePayment { get; set; } = false;
        public decimal AdvancePaymentPercentage { get; set; } = 50; // % de seña requerida
        public bool SendEmailReminders { get; set; } = true;
        public bool SendWhatsAppReminders { get; set; } = false;
        public int ReminderHours { get; set; } = 24; // Horas antes de enviar recordatorio
        public bool AllowCancellation { get; set; } = true;
        public int CancellationHours { get; set; } = 24; // Horas mínimas para cancelar
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public User Admin { get; set; } = null!;
        public ICollection<User> Employees { get; set; } = new List<User>();
    }
}
