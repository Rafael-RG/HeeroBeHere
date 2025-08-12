using subscription_booking_app.backend.Data;
using subscription_booking_app.backend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace subscription_booking_app.backend.Services
{
    public class BusinessProfileService
    {
        private readonly AppDbContext _context;

        public BusinessProfileService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BusinessProfile?> GetBusinessProfileByAdminIdAsync(Guid adminId)
        {
            return await _context.BusinessProfiles
                .Include(bp => bp.Admin)
                .FirstOrDefaultAsync(bp => bp.AdminId == adminId);
        }

        public async Task<BusinessProfile?> GetBusinessProfileByIdAsync(Guid id)
        {
            return await _context.BusinessProfiles
                .Include(bp => bp.Admin)
                .FirstOrDefaultAsync(bp => bp.Id == id);
        }

        public async Task<BusinessProfile> CreateBusinessProfileAsync(BusinessProfile businessProfile)
        {
            businessProfile.Id = Guid.NewGuid();
            businessProfile.CreatedAt = DateTime.UtcNow;
            businessProfile.UpdatedAt = DateTime.UtcNow;

            _context.BusinessProfiles.Add(businessProfile);
            await _context.SaveChangesAsync();
            
            return businessProfile;
        }

        public async Task<BusinessProfile?> UpdateBusinessProfileAsync(Guid id, BusinessProfile businessProfile)
        {
            var existingProfile = await _context.BusinessProfiles.FindAsync(id);
            if (existingProfile == null)
            {
                return null;
            }

            // Actualizar propiedades
            existingProfile.BusinessName = businessProfile.BusinessName;
            existingProfile.BusinessType = businessProfile.BusinessType;
            existingProfile.Description = businessProfile.Description;
            existingProfile.Address = businessProfile.Address;
            existingProfile.Phone = businessProfile.Phone;
            existingProfile.Email = businessProfile.Email;
            existingProfile.Website = businessProfile.Website;
            existingProfile.Logo = businessProfile.Logo;
            existingProfile.PrimaryColor = businessProfile.PrimaryColor;
            existingProfile.SecondaryColor = businessProfile.SecondaryColor;
            existingProfile.WorkingDays = businessProfile.WorkingDays;
            existingProfile.StartTime = businessProfile.StartTime;
            existingProfile.EndTime = businessProfile.EndTime;
            existingProfile.SlotDurationMinutes = businessProfile.SlotDurationMinutes;
            existingProfile.BreakTimeMinutes = businessProfile.BreakTimeMinutes;
            existingProfile.AllowOnlinePayments = businessProfile.AllowOnlinePayments;
            existingProfile.RequireAdvancePayment = businessProfile.RequireAdvancePayment;
            existingProfile.AdvancePaymentPercentage = businessProfile.AdvancePaymentPercentage;
            existingProfile.SendEmailReminders = businessProfile.SendEmailReminders;
            existingProfile.SendWhatsAppReminders = businessProfile.SendWhatsAppReminders;
            existingProfile.ReminderHours = businessProfile.ReminderHours;
            existingProfile.AllowCancellation = businessProfile.AllowCancellation;
            existingProfile.CancellationHours = businessProfile.CancellationHours;
            existingProfile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingProfile;
        }

        public async Task<bool> DeleteBusinessProfileAsync(Guid id)
        {
            var businessProfile = await _context.BusinessProfiles.FindAsync(id);
            if (businessProfile == null)
            {
                return false;
            }

            _context.BusinessProfiles.Remove(businessProfile);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> BusinessProfileExistsForAdminAsync(Guid adminId)
        {
            return await _context.BusinessProfiles.AnyAsync(bp => bp.AdminId == adminId);
        }

        public async Task<List<BusinessProfile>> GetAllBusinessProfilesAsync()
        {
            return await _context.BusinessProfiles
                .Include(bp => bp.Admin)
                .ToListAsync();
        }

        // Métodos auxiliares para configuraciones específicas
        public async Task<bool> UpdateWorkingHoursAsync(Guid businessId, TimeSpan startTime, TimeSpan endTime, string workingDays)
        {
            var business = await _context.BusinessProfiles.FindAsync(businessId);
            if (business == null) return false;

            business.StartTime = startTime;
            business.EndTime = endTime;
            business.WorkingDays = workingDays;
            business.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdatePaymentSettingsAsync(Guid businessId, bool allowOnlinePayments, bool requireAdvancePayment, decimal advancePaymentPercentage)
        {
            var business = await _context.BusinessProfiles.FindAsync(businessId);
            if (business == null) return false;

            business.AllowOnlinePayments = allowOnlinePayments;
            business.RequireAdvancePayment = requireAdvancePayment;
            business.AdvancePaymentPercentage = advancePaymentPercentage;
            business.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateNotificationSettingsAsync(Guid businessId, bool sendEmailReminders, bool sendWhatsAppReminders, int reminderHours)
        {
            var business = await _context.BusinessProfiles.FindAsync(businessId);
            if (business == null) return false;

            business.SendEmailReminders = sendEmailReminders;
            business.SendWhatsAppReminders = sendWhatsAppReminders;
            business.ReminderHours = reminderHours;
            business.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
