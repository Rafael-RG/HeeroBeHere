export interface User {
    id: string;
    name: string;
    email: string;
    subscriptionStatus: 'active' | 'inactive' | 'trial';
    trialEndDate?: Date;
}

export interface Service {
    id: string;
    name: string;
    description: string;
    duration: number; // in minutes
    price: number;
}

export interface Appointment {
    id: string;
    userId: string;
    serviceId: string;
    appointmentDate: Date;
    status: 'scheduled' | 'completed' | 'canceled';
}

export interface Subscription {
    id: string;
    userId: string;
    startDate: Date;
    endDate: Date;
    isTrial: boolean;
}

// Interfaces para gestión de negocios Here

export interface BusinessProfile {
    id: string;
    adminId: string;
    businessName: string;
    description: string;
    logoUrl?: string;
    address: string;
    phone: string;
    email: string;
    website?: string;
    timezone: string;
    currency: string;
    
    // Configuración de horarios
    workingDays: string; // JSON string de días
    workingHours: string; // JSON string de horarios
    
    // Configuración de pagos
    acceptsAdvancePayments: boolean;
    advancePaymentPercentage: number;
    paymentGateways: string; // JSON string
    mercadoPagoAccessToken?: string;
    stripeSecretKey?: string;
    
    // Configuración de notificaciones
    sendEmailReminders: boolean;
    sendWhatsAppReminders: boolean;
    emailReminderHours: number;
    whatsappReminderHours: number;
    whatsappBusinessApiToken?: string;
    
    // Configuración de marca
    primaryColor: string;
    secondaryColor: string;
    customCss?: string;
    
    createdAt: Date;
    updatedAt: Date;
}

export interface CustomerProfile {
    id: string;
    userId: string;
    businessId: string;
    firstName: string;
    lastName: string;
    phone?: string;
    dateOfBirth?: Date;
    notes?: string;
    customerSegment: 'VIP' | 'Regular' | 'New' | 'Inactive';
    totalSpent: number;
    appointmentCount: number;
    lastAppointmentDate?: Date;
    averageRating?: number;
    preferredServiceTypes?: string;
    tags?: string;
    createdAt: Date;
    updatedAt: Date;
}

export interface NotificationTemplate {
    id?: string;
    businessId: string;
    name: string;
    type: 'appointment_confirmation' | 'appointment_reminder' | 'appointment_cancelled' | 'payment_confirmation' | 'welcome' | 'custom';
    subject?: string;
    content: string;
    channel: 'email' | 'sms' | 'whatsapp' | 'push';
    channels?: string[];
    variables?: string[];
    isActive: boolean;
    createdAt?: string;
    updatedAt?: string;
}

export interface NotificationLog {
    id: string;
    appointmentId?: string;
    customerId?: string;
    type: string;
    channel: string;
    status: string; // sent, failed, pending, scheduled
    message: string;
    errorMessage?: string;
    sentAt?: Date;
    scheduledFor: Date;
    createdAt: Date;
}

export interface Payment {
    id?: string;
    appointmentId?: string;
    businessId: string;
    customerId?: string;
    amount: number;
    currency: string;
    paymentMethod: string;
    status: 'pending' | 'completed' | 'failed' | 'cancelled' | 'refunded';
    gatewayType?: string;
    gatewayPaymentId?: string;
    gatewayResponse?: any;
    metadata?: any;
    description?: string;
    createdAt?: string;
    updatedAt?: string;
}

export interface Invoice {
    id: string;
    appointmentId: string;
    customerId: string;
    businessId: string;
    invoiceNumber: string;
    subtotal: number;
    tax: number;
    total: number;
    currency: string;
    status: string; // draft, sent, paid, overdue, cancelled
    dueDate: Date;
    paidDate?: Date;
    notes?: string;
    items: string; // JSON string
    createdAt: Date;
    updatedAt: Date;
}

export interface ServiceCategory {
    id: string;
    businessId: string;
    name: string;
    description?: string;
    colorCode?: string;
    isActive: boolean;
    sortOrder: number;
    createdAt: Date;
    updatedAt: Date;
}

export interface ServiceType {
    id: string;
    businessId: string;
    categoryId?: string;
    name: string;
    description?: string;
    duration: number; // in minutes
    price: number;
    currency: string;
    isActive: boolean;
    maxAdvanceBookingDays?: number;
    minAdvanceBookingHours?: number;
    allowOnlineBooking: boolean;
    requiresDeposit: boolean;
    depositAmount?: number;
    cancellationPolicy?: string;
    createdAt: Date;
    updatedAt: Date;
}

// Tipos para estadísticas y reportes
export interface CustomerSegmentStats {
    segment: string;
    count: number;
    totalSpent: number;
    averageSpent: number;
}

export interface RevenueReport {
    totalRevenue: number;
    monthlyRevenue: number;
    pendingPayments: number;
    completedPayments: number;
    currency: string;
    periodStart: Date;
    periodEnd: Date;
}

// Tipos para requests
export interface CreateBusinessProfileRequest {
    businessName: string;
    description: string;
    address: string;
    phone: string;
    email: string;
    website?: string;
    timezone: string;
    currency: string;
    primaryColor: string;
    secondaryColor: string;
}

export interface UpdateBusinessProfileRequest extends Partial<CreateBusinessProfileRequest> {
    logoUrl?: string;
    customCss?: string;
}

export interface NotificationSettingsRequest {
    sendEmailReminders: boolean;
    sendWhatsAppReminders: boolean;
    emailReminderHours: number;
    whatsappReminderHours: number;
    whatsappBusinessApiToken?: string;
}

export interface PaymentSettingsRequest {
    acceptsAdvancePayments: boolean;
    advancePaymentPercentage: number;
    paymentGateways: string[];
    mercadoPagoAccessToken?: string;
    stripeSecretKey?: string;
}

export interface WorkingHoursRequest {
    workingDays: string[];
    workingHours: { [key: string]: { start: string; end: string } };
}