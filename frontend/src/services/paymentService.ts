import axios from 'axios';
import { Payment, Invoice, RevenueReport } from '../types';

const API_BASE_URL = 'http://localhost:7071/api';

export const paymentService = {
    // Crear pago
    create: async (data: Partial<Payment>): Promise<Payment> => {
        const response = await axios.post(`${API_BASE_URL}/payments`, data);
        return response.data;
    },

    // Crear pago anticipado
    createAdvance: async (appointmentId: string, percentage: number): Promise<Payment> => {
        const response = await axios.post(`${API_BASE_URL}/payments/advance`, {
            appointmentId,
            percentage
        });
        return response.data;
    },

    // Obtener pago por ID
    get: async (id: string): Promise<Payment> => {
        const response = await axios.get(`${API_BASE_URL}/payments/${id}`);
        return response.data;
    },

    // Obtener pagos por cita
    getByAppointment: async (appointmentId: string): Promise<Payment[]> => {
        const response = await axios.get(`${API_BASE_URL}/payments/appointment/${appointmentId}`);
        return response.data;
    },

    // Obtener pagos por negocio
    getPaymentsByBusiness: async (businessId: string): Promise<Payment[]> => {
        const response = await axios.get(`${API_BASE_URL}/payments/business/${businessId}`);
        return response.data;
    },

    // Obtener estadísticas de pagos
    getPaymentStats: async (businessId: string): Promise<any> => {
        const response = await axios.get(`${API_BASE_URL}/payments/stats/${businessId}`);
        return response.data;
    },

    // Reembolsar pago
    refundPayment: async (paymentId: string): Promise<Payment> => {
        const response = await axios.post(`${API_BASE_URL}/payments/${paymentId}/refund`);
        return response.data;
    },

    // Generar link de pago
    generatePaymentLink: async (paymentId: string): Promise<{ paymentUrl: string }> => {
        const response = await axios.post(`${API_BASE_URL}/payments/${paymentId}/payment-link`);
        return response.data;
    },

    // Actualizar estado de pago
    updateStatus: async (id: string, status: string, gatewayPaymentId?: string): Promise<Payment> => {
        const response = await axios.put(`${API_BASE_URL}/payments/${id}/status`, {
            status,
            gatewayPaymentId
        });
        return response.data;
    },

    // Procesar webhook de pago
    processWebhook: async (gatewayType: string, data: any): Promise<{ success: boolean }> => {
        const response = await axios.post(`${API_BASE_URL}/payments/webhook/${gatewayType}`, data);
        return response.data;
    },

    // Obtener facturas por negocio
    getInvoicesByBusiness: async (businessId: string): Promise<Invoice[]> => {
        const response = await axios.get(`${API_BASE_URL}/invoices/business/${businessId}`);
        return response.data;
    },

    // Crear factura
    createInvoice: async (data: any): Promise<Invoice> => {
        const response = await axios.post(`${API_BASE_URL}/invoices`, data);
        return response.data;
    }
};

export const invoiceService = {
    // Crear invoice
    create: async (data: Partial<Invoice>): Promise<Invoice> => {
        const response = await axios.post(`${API_BASE_URL}/invoices`, data);
        return response.data;
    },

    // Crear invoice desde cita
    createFromAppointment: async (appointmentId: string): Promise<Invoice> => {
        const response = await axios.post(`${API_BASE_URL}/invoices/from-appointment/${appointmentId}`);
        return response.data;
    },

    // Obtener invoice por ID
    get: async (id: string): Promise<Invoice> => {
        const response = await axios.get(`${API_BASE_URL}/invoices/${id}`);
        return response.data;
    },

    // Obtener invoices por negocio
    getByBusiness: async (businessId: string): Promise<Invoice[]> => {
        const response = await axios.get(`${API_BASE_URL}/invoices/business/${businessId}`);
        return response.data;
    }
};

export const reportsService = {
    // Obtener reporte de ingresos
    getRevenue: async (businessId: string, startDate: string, endDate: string): Promise<RevenueReport> => {
        const response = await axios.get(
            `${API_BASE_URL}/reports/revenue/${businessId}?startDate=${startDate}&endDate=${endDate}`
        );
        return response.data;
    }
};
