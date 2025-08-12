using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using subscription_booking_app.backend.Services;
using System;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Functions
{
    public class PaymentFunctions
    {
        private readonly AppDbContext _context;
        private readonly PaymentService _paymentService;
        private readonly ILogger<PaymentFunctions> _logger;

        public PaymentFunctions(AppDbContext context, ILogger<PaymentFunctions> logger)
        {
            _context = context;
            _paymentService = new PaymentService(context);
            _logger = logger;
        }

        [Function("CreatePayment")]
        public async Task<HttpResponseData> CreatePayment(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "payments")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var payment = JsonSerializer.Deserialize<Payment>(requestBody);

                if (payment == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid payment data");
                    return badResponse;
                }

                var createdPayment = await _paymentService.CreatePaymentAsync(payment);
                
                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(createdPayment));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetPayment")]
        public async Task<HttpResponseData> GetPayment(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "payments/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var paymentGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid payment ID format");
                    return badResponse;
                }

                var payment = await _paymentService.GetPaymentByIdAsync(paymentGuid);
                
                if (payment == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Payment not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(payment));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetPaymentsByAppointment")]
        public async Task<HttpResponseData> GetPaymentsByAppointment(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "payments/appointment/{appointmentId}")] HttpRequestData req,
            string appointmentId)
        {
            try
            {
                if (!Guid.TryParse(appointmentId, out var appointmentGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid appointment ID format");
                    return badResponse;
                }

                var payments = await _paymentService.GetPaymentsByAppointmentAsync(appointmentGuid);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(payments));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payments by appointment");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("UpdatePaymentStatus")]
        public async Task<HttpResponseData> UpdatePaymentStatus(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = "payments/{id}/status")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var paymentGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid payment ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var statusUpdate = JsonSerializer.Deserialize<PaymentStatusUpdate>(requestBody);

                if (statusUpdate == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid status update data");
                    return badResponse;
                }

                var updated = await _paymentService.UpdatePaymentStatusAsync(
                    paymentGuid, statusUpdate.Status, statusUpdate.ExternalPaymentId, statusUpdate.GatewayResponse);

                if (!updated)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Payment not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment status");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("CreateAdvancePayment")]
        public async Task<HttpResponseData> CreateAdvancePayment(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "payments/advance")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var advancePaymentRequest = JsonSerializer.Deserialize<AdvancePaymentRequest>(requestBody);

                if (advancePaymentRequest == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid advance payment request data");
                    return badResponse;
                }

                var payment = await _paymentService.CreateAdvancePaymentAsync(
                    advancePaymentRequest.AppointmentId, advancePaymentRequest.PaymentMethod);

                if (payment == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Could not create advance payment");
                    return badResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(payment));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating advance payment");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GeneratePaymentLink")]
        public async Task<HttpResponseData> GeneratePaymentLink(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "payments/{id}/payment-link")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var paymentGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid payment ID format");
                    return badResponse;
                }

                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var linkRequest = JsonSerializer.Deserialize<PaymentLinkRequest>(requestBody);

                var gatewayType = linkRequest?.GatewayType ?? "mercadopago";
                var paymentLink = await _paymentService.GeneratePaymentLinkAsync(paymentGuid, gatewayType);

                if (string.IsNullOrEmpty(paymentLink))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Could not generate payment link");
                    return badResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(new { PaymentLink = paymentLink }));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating payment link");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("ProcessPaymentWebhook")]
        public async Task<HttpResponseData> ProcessPaymentWebhook(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "payments/webhook/{gatewayType}")] HttpRequestData req,
            string gatewayType)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var webhookData = JsonSerializer.Deserialize<PaymentWebhookData>(requestBody);

                if (webhookData == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid webhook data");
                    return badResponse;
                }

                var processed = await _paymentService.ProcessPaymentWebhookAsync(
                    gatewayType, webhookData.ExternalPaymentId, webhookData.Status, requestBody);

                if (!processed)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Payment not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("{\"success\": true}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment webhook");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("CreateInvoice")]
        public async Task<HttpResponseData> CreateInvoice(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "invoices")] HttpRequestData req)
        {
            try
            {
                var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var invoice = JsonSerializer.Deserialize<Invoice>(requestBody);

                if (invoice == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid invoice data");
                    return badResponse;
                }

                var createdInvoice = await _paymentService.CreateInvoiceAsync(invoice);
                
                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(createdInvoice));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("CreateInvoiceFromAppointment")]
        public async Task<HttpResponseData> CreateInvoiceFromAppointment(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "invoices/from-appointment/{appointmentId}")] HttpRequestData req,
            string appointmentId)
        {
            try
            {
                if (!Guid.TryParse(appointmentId, out var appointmentGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid appointment ID format");
                    return badResponse;
                }

                var invoice = await _paymentService.CreateInvoiceFromAppointmentAsync(appointmentGuid);

                if (invoice == null)
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Could not create invoice from appointment");
                    return badResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.Created);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(invoice));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice from appointment");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetInvoicesByBusiness")]
        public async Task<HttpResponseData> GetInvoicesByBusiness(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "invoices/business/{businessId}")] HttpRequestData req,
            string businessId)
        {
            try
            {
                if (!Guid.TryParse(businessId, out var businessGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business ID format");
                    return badResponse;
                }

                var invoices = await _paymentService.GetInvoicesByBusinessAsync(businessGuid);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(invoices));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting invoices by business");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetInvoice")]
        public async Task<HttpResponseData> GetInvoice(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "invoices/{id}")] HttpRequestData req,
            string id)
        {
            try
            {
                if (!Guid.TryParse(id, out var invoiceGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid invoice ID format");
                    return badResponse;
                }

                var invoice = await _paymentService.GetInvoiceByIdAsync(invoiceGuid);
                
                if (invoice == null)
                {
                    var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                    await notFoundResponse.WriteStringAsync("Invoice not found");
                    return notFoundResponse;
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(invoice));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting invoice");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }

        [Function("GetRevenueReport")]
        public async Task<HttpResponseData> GetRevenueReport(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "reports/revenue/{businessId}")] HttpRequestData req,
            string businessId)
        {
            try
            {
                if (!Guid.TryParse(businessId, out var businessGuid))
                {
                    var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await badResponse.WriteStringAsync("Invalid business ID format");
                    return badResponse;
                }

                DateTime? fromDate = null;
                DateTime? toDate = null;

                var fromDateStr = req.Query["fromDate"];
                var toDateStr = req.Query["toDate"];

                if (!string.IsNullOrEmpty(fromDateStr) && DateTime.TryParse(fromDateStr, out var parsedFromDate))
                {
                    fromDate = parsedFromDate;
                }

                if (!string.IsNullOrEmpty(toDateStr) && DateTime.TryParse(toDateStr, out var parsedToDate))
                {
                    toDate = parsedToDate;
                }

                var totalRevenue = await _paymentService.GetTotalRevenueAsync(businessGuid, fromDate, toDate);
                
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(JsonSerializer.Serialize(new { TotalRevenue = totalRevenue }));
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting revenue report");
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteStringAsync("Internal server error");
                return errorResponse;
            }
        }
    }

    // DTOs para las requests
    public class PaymentStatusUpdate
    {
        public string Status { get; set; } = string.Empty;
        public string ExternalPaymentId { get; set; } = string.Empty;
        public string GatewayResponse { get; set; } = string.Empty;
    }

    public class AdvancePaymentRequest
    {
        public Guid AppointmentId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
    }

    public class PaymentLinkRequest
    {
        public string GatewayType { get; set; } = "mercadopago";
    }

    public class PaymentWebhookData
    {
        public string ExternalPaymentId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
