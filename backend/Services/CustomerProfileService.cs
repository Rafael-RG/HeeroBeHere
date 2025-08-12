using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Services
{
    public class CustomerProfileService
    {
        private readonly AppDbContext _context;

        public CustomerProfileService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CustomerProfile?> GetCustomerProfileAsync(Guid userId, Guid businessId)
        {
            return await _context.CustomerProfiles
                .Include(cp => cp.User)
                .Include(cp => cp.Business)
                .FirstOrDefaultAsync(cp => cp.UserId == userId && cp.BusinessId == businessId);
        }

        public async Task<CustomerProfile?> GetCustomerProfileByIdAsync(Guid id)
        {
            return await _context.CustomerProfiles
                .Include(cp => cp.User)
                .Include(cp => cp.Business)
                .Include(cp => cp.Appointments)
                .FirstOrDefaultAsync(cp => cp.Id == id);
        }

        public async Task<List<CustomerProfile>> GetCustomersByBusinessAsync(Guid businessId)
        {
            return await _context.CustomerProfiles
                .Include(cp => cp.User)
                .Where(cp => cp.BusinessId == businessId)
                .OrderBy(cp => cp.FirstName)
                .ThenBy(cp => cp.LastName)
                .ToListAsync();
        }

        public async Task<CustomerProfile> CreateOrUpdateCustomerProfileAsync(Guid userId, Guid businessId, CustomerProfile customerData)
        {
            var existingProfile = await GetCustomerProfileAsync(userId, businessId);

            if (existingProfile != null)
            {
                // Actualizar perfil existente
                existingProfile.FirstName = customerData.FirstName;
                existingProfile.LastName = customerData.LastName;
                existingProfile.DateOfBirth = customerData.DateOfBirth;
                existingProfile.Phone = customerData.Phone;
                existingProfile.Address = customerData.Address;
                existingProfile.Notes = customerData.Notes;
                existingProfile.PreferredContactMethod = customerData.PreferredContactMethod;
                existingProfile.AllowMarketing = customerData.AllowMarketing;
                existingProfile.PreferredTimeSlots = customerData.PreferredTimeSlots;
                existingProfile.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return existingProfile;
            }
            else
            {
                // Crear nuevo perfil
                var newProfile = new CustomerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    BusinessId = businessId,
                    FirstName = customerData.FirstName,
                    LastName = customerData.LastName,
                    DateOfBirth = customerData.DateOfBirth,
                    Phone = customerData.Phone,
                    Address = customerData.Address,
                    Notes = customerData.Notes,
                    PreferredContactMethod = customerData.PreferredContactMethod,
                    AllowMarketing = customerData.AllowMarketing,
                    PreferredTimeSlots = customerData.PreferredTimeSlots,
                    Status = "Active",
                    CustomerSegment = "New",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.CustomerProfiles.Add(newProfile);
                await _context.SaveChangesAsync();
                return newProfile;
            }
        }

        public async Task<bool> UpdateCustomerStatsAsync(Guid customerId, string appointmentStatus)
        {
            var customer = await _context.CustomerProfiles.FindAsync(customerId);
            if (customer == null) return false;

            customer.TotalAppointments++;

            switch (appointmentStatus.ToLower())
            {
                case "completed":
                    customer.CompletedAppointments++;
                    customer.LastAppointmentDate = DateTime.UtcNow;
                    break;
                case "cancelled":
                    customer.CancelledAppointments++;
                    break;
                case "no_show":
                    customer.NoShowAppointments++;
                    break;
            }

            // Actualizar segmento del cliente basado en estadísticas
            await UpdateCustomerSegmentAsync(customer);

            customer.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateCustomerSpentAsync(Guid customerId, decimal amount)
        {
            var customer = await _context.CustomerProfiles.FindAsync(customerId);
            if (customer == null) return false;

            customer.TotalSpent += amount;
            await UpdateCustomerSegmentAsync(customer);
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        private async Task UpdateCustomerSegmentAsync(CustomerProfile customer)
        {
            // Lógica para determinar el segmento del cliente
            if (customer.TotalSpent > 10000 || customer.CompletedAppointments > 20)
            {
                customer.CustomerSegment = "VIP";
            }
            else if (customer.CompletedAppointments > 5)
            {
                customer.CustomerSegment = "Regular";
            }
            else if (customer.TotalAppointments == 0)
            {
                customer.CustomerSegment = "New";
            }
            else if (customer.LastAppointmentDate < DateTime.UtcNow.AddMonths(-6))
            {
                customer.CustomerSegment = "Inactive";
            }

            await Task.CompletedTask;
        }

        public async Task<bool> UpdateCustomerStatusAsync(Guid customerId, string status)
        {
            var customer = await _context.CustomerProfiles.FindAsync(customerId);
            if (customer == null) return false;

            customer.Status = status;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateNextAppointmentAsync(Guid customerId, DateTime? nextAppointmentDate)
        {
            var customer = await _context.CustomerProfiles.FindAsync(customerId);
            if (customer == null) return false;

            customer.NextAppointmentDate = nextAppointmentDate;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        // Métodos de estadísticas y reportes
        public async Task<Dictionary<string, int>> GetCustomerSegmentStatsAsync(Guid businessId)
        {
            var customers = await _context.CustomerProfiles
                .Where(cp => cp.BusinessId == businessId)
                .ToListAsync();

            return customers
                .GroupBy(c => c.CustomerSegment)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public async Task<List<CustomerProfile>> GetTopCustomersAsync(Guid businessId, int limit = 10)
        {
            return await _context.CustomerProfiles
                .Include(cp => cp.User)
                .Where(cp => cp.BusinessId == businessId)
                .OrderByDescending(cp => cp.TotalSpent)
                .ThenByDescending(cp => cp.CompletedAppointments)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<List<CustomerProfile>> SearchCustomersAsync(Guid businessId, string searchTerm)
        {
            var lowerSearchTerm = searchTerm.ToLower();
            
            return await _context.CustomerProfiles
                .Include(cp => cp.User)
                .Where(cp => cp.BusinessId == businessId &&
                    (cp.FirstName.ToLower().Contains(lowerSearchTerm) ||
                     cp.LastName.ToLower().Contains(lowerSearchTerm) ||
                     cp.Phone.Contains(searchTerm) ||
                     cp.User.Email.ToLower().Contains(lowerSearchTerm)))
                .OrderBy(cp => cp.FirstName)
                .ThenBy(cp => cp.LastName)
                .ToListAsync();
        }

        public async Task<bool> DeleteCustomerProfileAsync(Guid customerId)
        {
            var customer = await _context.CustomerProfiles.FindAsync(customerId);
            if (customer == null) return false;

            _context.CustomerProfiles.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
