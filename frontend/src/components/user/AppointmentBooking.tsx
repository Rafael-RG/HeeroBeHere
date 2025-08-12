import React, { useState, useEffect } from 'react';
import { fetchServices, bookAppointment } from '../../services/api';

interface Service {
    id: string;
    name: string;
    description: string;
}

const AppointmentBooking: React.FC = () => {
    const [services, setServices] = useState<Service[]>([]);
    const [selectedService, setSelectedService] = useState('');
    const [appointmentDate, setAppointmentDate] = useState('');
    const [message, setMessage] = useState('');

    useEffect(() => {
        const loadServices = async () => {
            try {
                const servicesData = await fetchServices();
                setServices(servicesData);
            } catch (error) {
                console.error('Error loading services:', error);
                setMessage('Failed to load services.');
            }
        };
        loadServices();
    }, []);

    const handleBooking = async () => {
        if (!selectedService || !appointmentDate) {
            setMessage('Please select a service and a date.');
            return;
        }

        try {
            const appointmentData = {
                serviceId: selectedService,
                appointmentDate: appointmentDate,
                userId: 'current-user-id' // This should come from auth context
            };
            
            const response = await bookAppointment(appointmentData);
            setMessage('Appointment booked successfully!');
            setSelectedService('');
            setAppointmentDate('');
        } catch (error) {
            console.error('Error booking appointment:', error);
            setMessage('Failed to book appointment. Please try again.');
        }
    };

    return (
        <div>
            <h2>Book an Appointment</h2>
            <div>
                <label>Select Service:</label>
                <select value={selectedService} onChange={(e) => setSelectedService(e.target.value)}>
                    <option value="">--Select a Service--</option>
                    {services.map((service) => (
                        <option key={service.id} value={service.id}>
                            {service.name}
                        </option>
                    ))}
                </select>
            </div>
            <div>
                <label>Select Date:</label>
                <input
                    type="date"
                    value={appointmentDate}
                    onChange={(e) => setAppointmentDate(e.target.value)}
                />
            </div>
            <button onClick={handleBooking}>Book Appointment</button>
            {message && <p>{message}</p>}
        </div>
    );
};

export default AppointmentBooking;