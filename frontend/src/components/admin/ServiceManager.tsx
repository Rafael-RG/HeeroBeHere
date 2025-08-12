import React, { useState, useEffect } from 'react';
import { createService, getServices, deleteService } from '../../services/api';

interface Service {
    id: string;
    name: string;
    description: string;
}

const ServiceManager: React.FC = () => {
    const [services, setServices] = useState<Service[]>([]);
    const [serviceName, setServiceName] = useState('');
    const [serviceDescription, setServiceDescription] = useState('');

    useEffect(() => {
        fetchServicesData();
    }, []);

    const fetchServicesData = async () => {
        try {
            const fetchedServices = await getServices();
            setServices(fetchedServices);
        } catch (error) {
            console.error('Error fetching services:', error);
        }
    };

    const handleCreateService = async () => {
        if (serviceName && serviceDescription) {
            try {
                await createService({ name: serviceName, description: serviceDescription });
                setServiceName('');
                setServiceDescription('');
                fetchServicesData();
            } catch (error) {
                console.error('Error creating service:', error);
            }
        }
    };

    const handleDeleteService = async (id: string) => {
        try {
            await deleteService(id);
            fetchServicesData();
        } catch (error) {
            console.error('Error deleting service:', error);
        }
    };

    return (
        <div>
            <h2>Service Manager</h2>
            <div>
                <input
                    type="text"
                    placeholder="Service Name"
                    value={serviceName}
                    onChange={(e) => setServiceName(e.target.value)}
                />
                <input
                    type="text"
                    placeholder="Service Description"
                    value={serviceDescription}
                    onChange={(e) => setServiceDescription(e.target.value)}
                />
                <button onClick={handleCreateService}>Create Service</button>
            </div>
            <ul>
                {services.map((service) => (
                    <li key={service.id}>
                        {service.name} - {service.description}
                        <button onClick={() => handleDeleteService(service.id)}>Delete</button>
                    </li>
                ))}
            </ul>
        </div>
    );
};

export default ServiceManager;