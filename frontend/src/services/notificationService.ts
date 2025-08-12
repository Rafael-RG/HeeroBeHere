import axios from 'axios';
import { NotificationTemplate, NotificationLog } from '../types';

const API_BASE_URL = 'http://localhost:7071/api';

export const notificationService = {
    // Templates
    templates: {
        // Obtener templates por negocio
        getByBusiness: async (businessId: string): Promise<NotificationTemplate[]> => {
            const response = await axios.get(`${API_BASE_URL}/notification-templates/${businessId}`);
            return response.data;
        },

        // Obtener template por ID
        get: async (id: string): Promise<NotificationTemplate> => {
            const response = await axios.get(`${API_BASE_URL}/notification-templates/single/${id}`);
            return response.data;
        },

        // Crear template
        create: async (data: Partial<NotificationTemplate>): Promise<NotificationTemplate> => {
            const response = await axios.post(`${API_BASE_URL}/notification-templates`, data);
            return response.data;
        },

        // Actualizar template
        update: async (id: string, data: Partial<NotificationTemplate>): Promise<NotificationTemplate> => {
            const response = await axios.put(`${API_BASE_URL}/notification-templates/${id}`, data);
            return response.data;
        },

        // Eliminar template
        delete: async (id: string): Promise<{ success: boolean }> => {
            const response = await axios.delete(`${API_BASE_URL}/notification-templates/${id}`);
            return response.data;
        }
    },

    // Envío de notificaciones
    // Enviar notificación
    send: async (appointmentId: string, customerId: string, type: string, channel: string): Promise<{ success: boolean }> => {
        const response = await axios.post(`${API_BASE_URL}/notifications/send`, {
            appointmentId,
            customerId,
            type,
            channel
        });
        return response.data;
    },

    // Programar recordatorio
    scheduleReminder: async (appointmentId: string, hoursBeforeAppointment: number): Promise<{ success: boolean }> => {
        const response = await axios.post(`${API_BASE_URL}/notifications/schedule-reminder`, {
            appointmentId,
            hoursBeforeAppointment
        });
        return response.data;
    },

    // Enviar recordatorios masivos
    sendBulkReminders: async (): Promise<{ success: boolean }> => {
        const response = await axios.post(`${API_BASE_URL}/notifications/bulk-reminders`);
        return response.data;
    },

    // Enviar notificación de prueba
    sendTest: async (templateId: string, testRecipient: string, channel: string): Promise<{ success: boolean }> => {
        const response = await axios.post(`${API_BASE_URL}/notifications/test`, {
            templateId,
            testRecipient,
            channel
        });
        return response.data;
    },

    // Logs
    logs: {
        // Obtener logs por cita
        getByAppointment: async (appointmentId: string): Promise<NotificationLog[]> => {
            const response = await axios.get(`${API_BASE_URL}/notification-logs/${appointmentId}`);
            return response.data;
        },

        // Obtener todos los logs
        getAll: async (): Promise<NotificationLog[]> => {
            const response = await axios.get(`${API_BASE_URL}/notification-logs`);
            return response.data;
        }
    },

    // Obtener estadísticas de notificaciones
    getNotificationStats: async (businessId: string): Promise<any> => {
        const response = await axios.get(`${API_BASE_URL}/notifications/stats/${businessId}`);
        return response.data;
    },

    // Enviar notificación de prueba
    sendTestNotification: async (data: any): Promise<any> => {
        const response = await axios.post(`${API_BASE_URL}/notifications/test`, data);
        return response.data;
    },

    // Alias methods for easier access
    getTemplatesByBusiness: async (businessId: string): Promise<NotificationTemplate[]> => {
        return notificationService.templates.getByBusiness(businessId);
    },

    createTemplate: async (data: any): Promise<NotificationTemplate> => {
        return notificationService.templates.create(data);
    },

    updateTemplate: async (id: string, data: any): Promise<NotificationTemplate> => {
        return notificationService.templates.update(id, data);
    },

    deleteTemplate: async (id: string): Promise<any> => {
        return notificationService.templates.delete(id);
    }
};
