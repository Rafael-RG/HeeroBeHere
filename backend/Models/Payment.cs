using System;

namespace subscription_booking_app.backend.Models
{
    public class Payment
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public Guid CustomerId { get; set; }
        public string PaymentType { get; set; } = string.Empty; // "advance_payment", "full_payment", "refund"
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "ARS";
        public string Status { get; set; } = string.Empty; // "pending", "completed", "failed", "refunded"
        public string PaymentMethod { get; set; } = string.Empty; // "mercadopago", "stripe", "cash", "transfer"
        public string ExternalPaymentId { get; set; } = string.Empty; // ID del procesador de pagos
        public string PaymentGatewayResponse { get; set; } = string.Empty; // JSON response del gateway
        public DateTime? PaidAt { get; set; }
        public DateTime? RefundedAt { get; set; }
        public string RefundReason { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public Appointment Appointment { get; set; } = null!;
        public CustomerProfile Customer { get; set; } = null!;
    }

    public class Invoice
    {
        public Guid Id { get; set; }
        public Guid BusinessId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid? AppointmentId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty; // "draft", "sent", "paid", "overdue", "cancelled"
        public string Notes { get; set; } = string.Empty;
        public string InvoiceData { get; set; } = string.Empty; // JSON con detalles de items
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public BusinessProfile Business { get; set; } = null!;
        public CustomerProfile Customer { get; set; } = null!;
        public Appointment Appointment { get; set; } = null!;
    }
}
