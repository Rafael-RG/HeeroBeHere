using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using subscription_booking_app.backend.Models;

namespace subscription_booking_app.backend.Services
{
    public class ServiceService
    {
        private readonly List<Service> _services;

        public ServiceService()
        {
            _services = new List<Service>();
        }

        public Task<List<Service>> GetAllServicesAsync()
        {
            return Task.FromResult(_services);
        }

        public Task<Service> GetServiceByIdAsync(Guid id)
        {
            var service = _services.Find(s => s.Id == id);
            return Task.FromResult(service);
        }

        public Task AddServiceAsync(Service service)
        {
            _services.Add(service);
            return Task.CompletedTask;
        }

        public Task UpdateServiceAsync(Service service)
        {
            var existingService = _services.Find(s => s.Id == service.Id);
            if (existingService != null)
            {
                existingService.Name = service.Name;
                existingService.Description = service.Description;
                existingService.Price = service.Price;
            }
            return Task.CompletedTask;
        }

        public Task DeleteServiceAsync(Guid id)
        {
            var service = _services.Find(s => s.Id == id);
            if (service != null)
            {
                _services.Remove(service);
            }
            return Task.CompletedTask;
        }
    }
}