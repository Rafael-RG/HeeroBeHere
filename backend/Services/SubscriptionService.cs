using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using subscription_booking_app.backend.Models;

namespace subscription_booking_app.backend.Services
{
    public class SubscriptionService
    {
        private readonly List<Subscription> subscriptions = new List<Subscription>();

        public Task<Subscription> CreateSubscription(Subscription subscription)
        {
            subscription.Id = Guid.NewGuid();
            subscriptions.Add(subscription);
            return Task.FromResult(subscription);
        }

        public Task<Subscription> GetSubscription(Guid id)
        {
            var subscription = subscriptions.Find(s => s.Id == id);
            return Task.FromResult(subscription);
        }

        public Task<List<Subscription>> GetAllSubscriptions()
        {
            return Task.FromResult(subscriptions);
        }

        public Task<bool> UpdateSubscription(Subscription subscription)
        {
            var existingSubscription = subscriptions.Find(s => s.Id == subscription.Id);
            if (existingSubscription != null)
            {
                existingSubscription.PlanName = subscription.PlanName;
                existingSubscription.Price = subscription.Price;
                existingSubscription.Status = subscription.Status;
                existingSubscription.IsActive = subscription.IsActive;
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> DeleteSubscription(Guid id)
        {
            var subscription = subscriptions.Find(s => s.Id == id);
            if (subscription != null)
            {
                subscriptions.Remove(subscription);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}