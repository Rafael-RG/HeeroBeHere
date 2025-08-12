using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Services
{
    public class PaymentService
    {
        private readonly AppDbContext _context;

        public PaymentService(AppDbContext context)
        {
            _context = context;
        }

        // Gestión de Pagos
        public async Task<Payment> CreatePaymentAsync(Payment payment)
        {
            payment.Id = Guid.NewGuid();
            payment.CreatedAt = DateTime.UtcNow;
            payment.UpdatedAt = DateTime.UtcNow;

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment?> GetPaymentByIdAsync(Guid paymentId)
        {
            return await _context.Payments
                .Include(p => p.Appointment)
                .ThenInclude(a => a.Service)
                .Include(p => p.Customer)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == paymentId);
        }

        public async Task<List<Payment>> GetPaymentsByAppointmentAsync(Guid appointmentId)
        {
            return await _context.Payments
                .Include(p => p.Customer)
                .ThenInclude(c => c.User)
                .Where(p => p.AppointmentId == appointmentId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Payment>> GetPaymentsByCustomerAsync(Guid customerId)
        {
            return await _context.Payments
                .Include(p => p.Appointment)
                .ThenInclude(a => a.Service)
                .Where(p => p.CustomerId == customerId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdatePaymentStatusAsync(Guid paymentId, string status, string? externalPaymentId = null, string? gatewayResponse = null)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null) return false;

            payment.Status = status;
            if (!string.IsNullOrEmpty(externalPaymentId))
            {
                payment.ExternalPaymentId = externalPaymentId;
            }
            if (!string.IsNullOrEmpty(gatewayResponse))
            {
                payment.PaymentGatewayResponse = gatewayResponse;
            }

            if (status == "completed")
            {
                payment.PaidAt = DateTime.UtcNow;
            }
            else if (status == "refunded")
            {
                payment.RefundedAt = DateTime.UtcNow;
            }

            payment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // Cálculo de pagos adelantados
        public async Task<decimal> CalculateAdvancePaymentAsync(Guid appointmentId)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Service)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment?.Service == null) return 0;

            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.AdminId == appointment.Service.CreatedByUserId);

            if (businessProfile == null || !businessProfile.RequireAdvancePayment) return 0;

            // Si el servicio tiene configuración específica de adelanto
            if (appointment.Service.RequireAdvancePayment && appointment.Service.AdvancePaymentAmount > 0)
            {
                return appointment.Service.AdvancePaymentAmount;
            }

            // Usar el porcentaje del perfil del negocio
            return appointment.Service.Price * (businessProfile.AdvancePaymentPercentage / 100);
        }

        public async Task<Payment?> CreateAdvancePaymentAsync(Guid appointmentId, string paymentMethod)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null) return null;

            var customerProfile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == appointment.UserId);

            if (customerProfile == null) return null;

            var advanceAmount = await CalculateAdvancePaymentAsync(appointmentId);
            if (advanceAmount <= 0) return null;

            var payment = new Payment
            {
                AppointmentId = appointmentId,
                CustomerId = customerProfile.Id,
                PaymentType = "advance_payment",
                Amount = advanceAmount,
                Currency = "ARS",
                Status = "pending",
                PaymentMethod = paymentMethod
            };

            return await CreatePaymentAsync(payment);
        }

        // Integración con gateways de pago (MercadoPago, Stripe, etc.)
        public async Task<string> GeneratePaymentLinkAsync(Guid paymentId, string gatewayType = "mercadopago")
        {
            var payment = await GetPaymentByIdAsync(paymentId);
            if (payment == null) return string.Empty;

            // Aquí se integraría con la API del gateway de pago
            // Por ahora devolvemos un link simulado
            switch (gatewayType.ToLower())
            {
                case "mercadopago":
                    return await GenerateMercadoPagoLinkAsync(payment);
                case "stripe":
                    return await GenerateStripeLinkAsync(payment);
                default:
                    return string.Empty;
            }
        }

        private async Task<string> GenerateMercadoPagoLinkAsync(Payment payment)
        {
            // Simulación de integración con MercadoPago
            // En producción aquí se llamaría a la API de MercadoPago
            await Task.Delay(100); // Simular llamada async

            var preferenceId = Guid.NewGuid().ToString("N")[..10];
            await UpdatePaymentStatusAsync(payment.Id, "pending", preferenceId);

            return $"https://www.mercadopago.com.ar/checkout/v1/redirect?pref_id={preferenceId}";
        }

        private async Task<string> GenerateStripeLinkAsync(Payment payment)
        {
            // Simulación de integración con Stripe
            await Task.Delay(100); // Simular llamada async

            var sessionId = Guid.NewGuid().ToString("N")[..10];
            await UpdatePaymentStatusAsync(payment.Id, "pending", sessionId);

            return $"https://checkout.stripe.com/pay/{sessionId}";
        }

        // Procesamiento de webhooks
        public async Task<bool> ProcessPaymentWebhookAsync(string gatewayType, string externalPaymentId, string status, string rawResponse)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.ExternalPaymentId == externalPaymentId);

            if (payment == null) return false;

            var mappedStatus = MapGatewayStatusToInternal(gatewayType, status);
            await UpdatePaymentStatusAsync(payment.Id, mappedStatus, externalPaymentId, rawResponse);

            // Si el pago se completó, actualizar estadísticas del cliente
            if (mappedStatus == "completed")
            {
                var customerService = new CustomerProfileService(_context);
                await customerService.UpdateCustomerSpentAsync(payment.CustomerId, payment.Amount);
            }

            return true;
        }

        private string MapGatewayStatusToInternal(string gatewayType, string externalStatus)
        {
            return gatewayType.ToLower() switch
            {
                "mercadopago" => externalStatus switch
                {
                    "approved" => "completed",
                    "pending" => "pending",
                    "rejected" => "failed",
                    "cancelled" => "cancelled",
                    "refunded" => "refunded",
                    _ => "pending"
                },
                "stripe" => externalStatus switch
                {
                    "succeeded" => "completed",
                    "pending" => "pending",
                    "failed" => "failed",
                    "canceled" => "cancelled",
                    "refunded" => "refunded",
                    _ => "pending"
                },
                _ => "pending"
            };
        }

        // Gestión de Facturas
        public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
        {
            invoice.Id = Guid.NewGuid();
            invoice.InvoiceNumber = await GenerateInvoiceNumberAsync(invoice.BusinessId);
            invoice.CreatedAt = DateTime.UtcNow;
            invoice.UpdatedAt = DateTime.UtcNow;

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task<Invoice?> CreateInvoiceFromAppointmentAsync(Guid appointmentId)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null) return null;

            var customerProfile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(cp => cp.UserId == appointment.UserId);

            if (customerProfile == null) return null;

            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.AdminId == appointment.Service.CreatedByUserId);

            if (businessProfile == null) return null;

            var invoice = new Invoice
            {
                BusinessId = businessProfile.Id,
                CustomerId = customerProfile.Id,
                AppointmentId = appointmentId,
                InvoiceDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(30),
                SubTotal = appointment.Service.Price,
                TaxAmount = 0, // Se puede calcular según la configuración del negocio
                TotalAmount = appointment.Service.Price,
                Status = "draft",
                Notes = $"Factura por servicio: {appointment.Service.Name}",
                InvoiceData = System.Text.Json.JsonSerializer.Serialize(new
                {
                    Items = new[]
                    {
                        new
                        {
                            Description = appointment.Service.Name,
                            Quantity = 1,
                            UnitPrice = appointment.Service.Price,
                            Total = appointment.Service.Price
                        }
                    }
                })
            };

            return await CreateInvoiceAsync(invoice);
        }

        private async Task<string> GenerateInvoiceNumberAsync(Guid businessId)
        {
            var lastInvoice = await _context.Invoices
                .Where(i => i.BusinessId == businessId)
                .OrderByDescending(i => i.CreatedAt)
                .FirstOrDefaultAsync();

            var year = DateTime.UtcNow.Year;
            var month = DateTime.UtcNow.Month;

            if (lastInvoice != null && lastInvoice.InvoiceNumber.StartsWith($"{year:0000}-{month:00}-"))
            {
                var lastNumber = int.Parse(lastInvoice.InvoiceNumber.Split('-')[2]);
                return $"{year:0000}-{month:00}-{(lastNumber + 1):0000}";
            }

            return $"{year:0000}-{month:00}-0001";
        }

        public async Task<List<Invoice>> GetInvoicesByBusinessAsync(Guid businessId)
        {
            return await _context.Invoices
                .Include(i => i.Customer)
                .ThenInclude(c => c.User)
                .Where(i => i.BusinessId == businessId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<Invoice?> GetInvoiceByIdAsync(Guid invoiceId)
        {
            return await _context.Invoices
                .Include(i => i.Business)
                .Include(i => i.Customer)
                .ThenInclude(c => c.User)
                .Include(i => i.Appointment)
                .ThenInclude(a => a.Service)
                .FirstOrDefaultAsync(i => i.Id == invoiceId);
        }

        // Reportes financieros
        public async Task<decimal> GetTotalRevenueAsync(Guid businessId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Payments
                .Include(p => p.Appointment)
                .ThenInclude(a => a.Service)
                .Where(p => p.Status == "completed");

            // Filtrar por negocio a través del servicio
            var businessProfile = await _context.BusinessProfiles.FindAsync(businessId);
            if (businessProfile != null)
            {
                query = query.Where(p => p.Appointment.Service.CreatedByUserId == businessProfile.AdminId);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(p => p.PaidAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(p => p.PaidAt <= toDate.Value);
            }

            return await query.SumAsync(p => p.Amount);
        }

        public async Task<Dictionary<string, decimal>> GetRevenueByMonthAsync(Guid businessId, int year)
        {
            var businessProfile = await _context.BusinessProfiles.FindAsync(businessId);
            if (businessProfile == null) return new Dictionary<string, decimal>();

            var payments = await _context.Payments
                .Include(p => p.Appointment)
                .ThenInclude(a => a.Service)
                .Where(p => p.Status == "completed" && 
                           p.PaidAt.HasValue && 
                           p.PaidAt.Value.Year == year &&
                           p.Appointment.Service.CreatedByUserId == businessProfile.AdminId)
                .ToListAsync();

            return payments
                .GroupBy(p => p.PaidAt!.Value.Month)
                .ToDictionary(
                    g => new DateTime(year, g.Key, 1).ToString("MMMM"),
                    g => g.Sum(p => p.Amount)
                );
        }
    }
}
