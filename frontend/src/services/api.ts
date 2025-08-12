import axios from 'axios';

const API_BASE_URL = 'http://localhost:7071/api'; // Updated to match Azure Functions port

// Function to create a new user
export const createUser = async (userData: any) => {
    const response = await axios.post(`${API_BASE_URL}/auth/register`, userData);
    return response.data;
};

// Function to log in a user
export const loginUser = async (credentials: any) => {
    const response = await axios.post(`${API_BASE_URL}/auth/login`, credentials);
    return response.data;
};

// Function to fetch services
export const fetchServices = async () => {
    const response = await axios.get(`${API_BASE_URL}/services`);
    return response.data;
};

// Alias for backward compatibility
export const getServices = fetchServices;

// Function to create a new service (admin only)
export const createService = async (serviceData: any) => {
    const response = await axios.post(`${API_BASE_URL}/services`, serviceData);
    return response.data;
};

// Function to delete a service
export const deleteService = async (serviceId: string) => {
    const response = await axios.delete(`${API_BASE_URL}/services/${serviceId}`);
    return response.data;
};

// Function to book an appointment
export const bookAppointment = async (appointmentData: any) => {
    const response = await axios.post(`${API_BASE_URL}/appointments`, appointmentData);
    return response.data;
};

// Function to fetch user appointments
export const fetchUserAppointments = async (userId: string) => {
    const response = await axios.get(`${API_BASE_URL}/appointments/user/${userId}`);
    return response.data;
};

// Function to manage subscriptions
export const manageSubscription = async (subscriptionData: any) => {
    const response = await axios.post(`${API_BASE_URL}/subscriptions`, subscriptionData);
    return response.data;
};