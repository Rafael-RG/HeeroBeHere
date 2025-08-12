using System;

namespace subscription_booking_app.backend.Models
{
    public class ServiceCategory
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty; // "Consulta", "Tratamiento", "Sesión"
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty; // URL del ícono de la categoría
        public string Color { get; set; } = string.Empty; // Color hexadecimal para la categoría
        public int DisplayOrder { get; set; } = 0; // Orden de visualización
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public Guid BusinessProfileId { get; set; }
        
        // Navigation properties
        public BusinessProfile BusinessProfile { get; set; } = null!;
    }
    
    public class ServiceType
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty; // "Salud", "Belleza", "Asesoría", "Educación"
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        
        // Configuraciones específicas por tipo de servicio
        public bool RequiresLicense { get; set; } = false; // Para servicios de salud que requieren licencia
        public bool AllowsOnlineBooking { get; set; } = true;
        public bool RequiresIdentification { get; set; } = false; // Para servicios que requieren identificación
        public int DefaultSessionDurationMinutes { get; set; } = 60;
    }
}
