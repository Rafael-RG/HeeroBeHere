using System;

namespace subscription_booking_app.backend.Models
{
    public class Service
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public TimeSpan Duration { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid CreatedByUserId { get; set; } // Admin que creó el servicio
        
        // Propiedades para funcionalidades de Here
        public string Category { get; set; } = string.Empty; // "Consulta", "Tratamiento", "Sesión", etc.
        public string ServiceType { get; set; } = string.Empty; // "Salud", "Belleza", "Asesoría"
        public string ImageUrl { get; set; } = string.Empty; // URL de imagen del servicio
        public bool RequireAdvancePayment { get; set; } = false;
        public decimal AdvancePaymentAmount { get; set; } = 0;
        public int PreparationTimeMinutes { get; set; } = 0; // Tiempo de preparación antes del servicio
        public int CleanupTimeMinutes { get; set; } = 0; // Tiempo de limpieza después del servicio
        public int MaxAdvanceBookingDays { get; set; } = 30; // Máximo días de anticipación para reservar
        public string Instructions { get; set; } = string.Empty; // Instrucciones para el cliente
        public bool IsOnlineService { get; set; } = false; // Servicio virtual/online
        public string OnlineMeetingLink { get; set; } = string.Empty; // Link para servicios online
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public User CreatedByUser { get; set; } = null!;
    }
}