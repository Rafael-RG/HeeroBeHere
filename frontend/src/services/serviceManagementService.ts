import axios from 'axios';
import { ServiceCategory, ServiceType } from '../types';

const API_BASE_URL = 'http://localhost:7071/api';

export const serviceCategoryService = {
    // Obtener categorías por negocio
    getByBusiness: async (businessId: string): Promise<ServiceCategory[]> => {
        const response = await axios.get(`${API_BASE_URL}/service-categories/${businessId}`);
        return response.data;
    },

    // Crear categoría
    create: async (data: Partial<ServiceCategory>): Promise<ServiceCategory> => {
        const response = await axios.post(`${API_BASE_URL}/service-categories`, data);
        return response.data;
    },

    // Actualizar categoría
    update: async (id: string, data: Partial<ServiceCategory>): Promise<ServiceCategory> => {
        const response = await axios.put(`${API_BASE_URL}/service-categories/${id}`, data);
        return response.data;
    },

    // Eliminar categoría
    delete: async (id: string): Promise<{ success: boolean }> => {
        const response = await axios.delete(`${API_BASE_URL}/service-categories/${id}`);
        return response.data;
    }
};

export const serviceTypeService = {
    // Obtener todos los tipos de servicio
    getAll: async (): Promise<ServiceType[]> => {
        const response = await axios.get(`${API_BASE_URL}/service-types`);
        return response.data;
    },

    // Obtener servicios por categoría
    getByCategory: async (categoryName: string): Promise<ServiceType[]> => {
        const response = await axios.get(`${API_BASE_URL}/services/category/${encodeURIComponent(categoryName)}`);
        return response.data;
    },

    // Obtener servicios por tipo
    getByType: async (serviceType: string): Promise<ServiceType[]> => {
        const response = await axios.get(`${API_BASE_URL}/services/type/${encodeURIComponent(serviceType)}`);
        return response.data;
    },

    // Crear tipo de servicio
    create: async (data: Partial<ServiceType>): Promise<ServiceType> => {
        const response = await axios.post(`${API_BASE_URL}/service-types`, data);
        return response.data;
    },

    // Actualizar tipo de servicio
    update: async (id: string, data: Partial<ServiceType>): Promise<ServiceType> => {
        const response = await axios.put(`${API_BASE_URL}/service-types/${id}`, data);
        return response.data;
    }
};
