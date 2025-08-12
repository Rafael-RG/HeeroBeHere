import axios from 'axios';
import { 
    BusinessProfile, 
    CreateBusinessProfileRequest, 
    UpdateBusinessProfileRequest,
    NotificationSettingsRequest,
    PaymentSettingsRequest,
    WorkingHoursRequest 
} from '../types';

const API_BASE_URL = 'http://localhost:7071/api';

export const businessProfileService = {
    // Crear perfil de negocio
    create: async (data: CreateBusinessProfileRequest): Promise<BusinessProfile> => {
        const response = await axios.post(`${API_BASE_URL}/business-profile`, data);
        return response.data;
    },

    // Obtener perfil de negocio por admin ID
    getByAdminId: async (adminId: string): Promise<BusinessProfile> => {
        // Usar el endpoint que sí existe
        const response = await axios.get(`${API_BASE_URL}/GetAllBusinessProfiles`);
        const allProfiles = response.data;
        console.log('All profiles from API:', allProfiles);
        console.log('Looking for adminId:', adminId);
        
        // La estructura real usa AdminId (no admin.id)
        const userProfile = allProfiles.find((profile: any) => {
            console.log('Comparing AdminId:', profile.AdminId, 'with:', adminId);
            return profile.AdminId === adminId;
        });
        
        console.log('Found user profile:', userProfile);
        
        if (!userProfile) {
            throw new Error('No business profile found for this admin');
        }
        return userProfile;
    },

    // Obtener todos los perfiles de negocio (admin)
    getAll: async (): Promise<BusinessProfile[]> => {
        const response = await axios.get(`${API_BASE_URL}/GetAllBusinessProfiles`);
        return response.data;
    },

    // Actualizar perfil de negocio
    update: async (id: string, data: UpdateBusinessProfileRequest): Promise<BusinessProfile> => {
        const response = await axios.put(`${API_BASE_URL}/business-profile/${id}`, data);
        return response.data;
    },

    // Actualizar configuración de notificaciones
    updateNotificationSettings: async (id: string, settings: NotificationSettingsRequest): Promise<BusinessProfile> => {
        const response = await axios.put(`${API_BASE_URL}/business-profile/${id}/notification-settings`, settings);
        return response.data;
    },

    // Actualizar configuración de pagos
    updatePaymentSettings: async (id: string, settings: PaymentSettingsRequest): Promise<BusinessProfile> => {
        const response = await axios.put(`${API_BASE_URL}/business-profile/${id}/payment-settings`, settings);
        return response.data;
    },

    // Actualizar horarios de trabajo
    updateWorkingHours: async (id: string, hours: WorkingHoursRequest): Promise<BusinessProfile> => {
        const response = await axios.put(`${API_BASE_URL}/business-profile/${id}/working-hours`, hours);
        return response.data;
    }
};
