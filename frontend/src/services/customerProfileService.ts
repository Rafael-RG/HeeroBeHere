import axios from 'axios';
import { CustomerProfile, CustomerSegmentStats } from '../types';

const API_BASE_URL = 'http://localhost:7071/api';

export const customerProfileService = {
    // Crear o actualizar perfil de cliente
    createOrUpdate: async (data: Partial<CustomerProfile>): Promise<CustomerProfile> => {
        const response = await axios.post(`${API_BASE_URL}/customer-profile`, data);
        return response.data;
    },

    // Obtener perfil de cliente por usuario y negocio
    get: async (userId: string, businessId: string): Promise<CustomerProfile> => {
        const response = await axios.get(`${API_BASE_URL}/customer-profile/${userId}/${businessId}`);
        return response.data;
    },

    // Obtener perfil de cliente por ID
    getById: async (id: string): Promise<CustomerProfile> => {
        const response = await axios.get(`${API_BASE_URL}/customer-profile/${id}`);
        return response.data;
    },

    // Obtener clientes por negocio
    getByBusiness: async (businessId: string): Promise<CustomerProfile[]> => {
        const response = await axios.get(`${API_BASE_URL}/customers/business/${businessId}`);
        return response.data;
    },

    // Buscar clientes
    search: async (businessId: string, query: string): Promise<CustomerProfile[]> => {
        const response = await axios.get(`${API_BASE_URL}/customers/search/${businessId}?q=${encodeURIComponent(query)}`);
        return response.data;
    },

    // Obtener top clientes
    getTopCustomers: async (businessId: string, limit: number = 10): Promise<CustomerProfile[]> => {
        const response = await axios.get(`${API_BASE_URL}/customers/top/${businessId}?limit=${limit}`);
        return response.data;
    },

    // Obtener estadísticas de segmentos
    getSegmentStats: async (businessId: string): Promise<CustomerSegmentStats[]> => {
        const response = await axios.get(`${API_BASE_URL}/customers/stats/${businessId}`);
        return response.data;
    },

    // Actualizar total gastado
    updateSpent: async (id: string, amount: number): Promise<CustomerProfile> => {
        const response = await axios.put(`${API_BASE_URL}/customer-profile/${id}/spent`, { amount });
        return response.data;
    },

    // Actualizar estadísticas
    updateStats: async (id: string): Promise<CustomerProfile> => {
        const response = await axios.put(`${API_BASE_URL}/customer-profile/${id}/stats`);
        return response.data;
    }
};
