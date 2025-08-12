using System;

namespace subscription_booking_app.backend.Models
{
    public class NotificationTemplate
    {
        public Guid Id { get; set; }
        public Guid BusinessId { get; set; }
        public string Type { get; set; } = string.Empty; // "appointment_reminder", "appointment_confirmation", "cancellation_confirmation"
        public string Channel { get; set; } = string.Empty; // "email", "whatsapp", "sms"
        public string Subject { get; set; } = string.Empty; // Para emails
        public string Message { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public BusinessProfile Business { get; set; } = null!;
    }

    public class NotificationLog
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public Guid CustomerId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // "sent", "failed", "pending"
        public string Message { get; set; } = string.Empty;
        public DateTime? SentAt { get; set; }
        public DateTime? ScheduledFor { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public Appointment Appointment { get; set; } = null!;
        public CustomerProfile Customer { get; set; } = null!;
    }
}
