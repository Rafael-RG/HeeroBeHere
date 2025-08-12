using System;

namespace subscription_booking_app.backend.Models
{
    public class Subscription
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string PlanName { get; set; } = string.Empty; // Free Trial, Basic, Premium, etc.
        public decimal Price { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? TrialEndDate { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; } = string.Empty; // Active, Cancelled, Expired, Trial
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}