import axios from 'axios';

const API_BASE_URL = 'http://localhost:7071/api';

export interface BusinessProfile {
  id: string;
  businessName: string;
  businessType: string;
  description: string;
  email: string;
  phone: string;
  address: string;
  website: string;
  logo: string;
  primaryColor: string;
  secondaryColor: string;
  workingDays: string[];
  startTime: string;
  endTime: string;
  slotDurationMinutes: number;
  allowOnlinePayments: boolean;
  requireAdvancePayment: boolean;
  admin: {
    id: string;
    fullName: string;
    email: string;
    phone: string;
    avatar: string;
  };
}

export interface CustomerProfile {
  id: string;
  userId: string;
  businessId: string;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  address: string;
  dateOfBirth: string;
  notes: string;
  preferredContactMethod: string;
  allowMarketing: boolean;
  totalAppointments: number;
  completedAppointments: number;
  cancelledAppointments: number;
  totalSpent: number;
  customerSegment: string;
  status: string;
  lastAppointmentDate: string;
  nextAppointmentDate: string;
  createdAt: string;
}

export interface RevenueReport {
  totalRevenue: number;
  monthlyRevenue: number;
  dailyAverage: number;
  topServices: Array<{
    serviceName: string;
    revenue: number;
    bookings: number;
  }>;
  monthlyTrend: Array<{
    month: string;
    revenue: number;
  }>;
}

export interface CustomerStats {
  totalCustomers: number;
  newCustomersThisMonth: number;
  segments: {
    [key: string]: number;
  };
  topCustomers: Array<{
    id: string;
    name: string;
    totalSpent: number;
    totalAppointments: number;
  }>;
}

export interface NotificationTemplate {
  id: string;
  businessId: string;
  type: string;
  channel: string;
  subject: string;
  message: string;
  isActive: boolean;
  createdAt: string;
}

// Get all business profiles
export const getAllBusinessProfiles = async (): Promise<BusinessProfile[]> => {
  const response = await axios.get(`${API_BASE_URL}/GetAllBusinessProfiles`);
  return response.data;
};

// Get customers by business
export const getCustomersByBusiness = async (businessId: string): Promise<CustomerProfile[]> => {
  const response = await axios.get(`${API_BASE_URL}/customers/business/${businessId}`);
  return response.data;
};

// Get revenue report
export const getRevenueReport = async (businessId: string, fromDate?: string, toDate?: string): Promise<RevenueReport> => {
  let url = `${API_BASE_URL}/reports/revenue/${businessId}`;
  const params = new URLSearchParams();
  if (fromDate) params.append('fromDate', fromDate);
  if (toDate) params.append('toDate', toDate);
  if (params.toString()) url += `?${params.toString()}`;
  
  const response = await axios.get(url);
  return response.data;
};

// Get top customers
export const getTopCustomers = async (businessId: string, limit: number = 10): Promise<CustomerProfile[]> => {
  const response = await axios.get(`${API_BASE_URL}/customers/top/${businessId}?limit=${limit}`);
  return response.data;
};

// Get customer segment stats
export const getCustomerSegmentStats = async (businessId: string): Promise<CustomerStats> => {
  const response = await axios.get(`${API_BASE_URL}/customers/stats/${businessId}`);
  return response.data;
};

// Get notification templates
export const getNotificationTemplates = async (businessId: string): Promise<NotificationTemplate[]> => {
  const response = await axios.get(`${API_BASE_URL}/notification-templates/${businessId}`);
  return response.data;
};

// Update notification template
export const updateNotificationTemplate = async (templateId: string, templateData: Partial<NotificationTemplate>): Promise<NotificationTemplate> => {
  const response = await axios.put(`${API_BASE_URL}/notification-templates/${templateId}`, templateData);
  return response.data;
};

// Create notification template
export const createNotificationTemplate = async (templateData: Omit<NotificationTemplate, 'id' | 'createdAt'>): Promise<NotificationTemplate> => {
  const response = await axios.post(`${API_BASE_URL}/notification-templates`, templateData);
  return response.data;
};

// Export all functions as adminService object
export const adminService = {
  getAllBusinessProfiles,
  getCustomersByBusiness,
  getRevenueReport,
  getTopCustomers,
  getCustomerSegmentStats,
  getNotificationTemplates,
  updateNotificationTemplate,
  createNotificationTemplate
};
