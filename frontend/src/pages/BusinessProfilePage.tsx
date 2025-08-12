import React, { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import './BusinessProfilePage.css';

interface BusinessProfile {
  id: string;
  adminId: string;
  businessName: string;
  businessType: string;
  description: string;
  address: string;
  phone: string;
  email: string;
  website: string;
  logo: string;
  primaryColor: string;
  secondaryColor: string;
  workingDays: string;
  startTime: string;
  endTime: string;
  slotDurationMinutes: number;
  breakTimeMinutes: number;
  allowOnlinePayments: boolean;
  requireAdvancePayment: boolean;
  advancePaymentPercentage: number;
  allowCancellation: boolean;
  cancellationHours: number;
  admin: {
    id: string;
    name: string;
    email: string;
  };
}

interface Service {
  id: string;
  name: string;
  description: string;
  price: number;
  duration: string;
  category: string;
  serviceType: string;
  imageUrl: string;
  isActive: boolean;
}

const BusinessProfilePage: React.FC = () => {
  const { adminId } = useParams<{ adminId: string }>();
  const [business, setBusiness] = useState<BusinessProfile | null>(null);
  const [services, setServices] = useState<Service[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string>('');

  useEffect(() => {
    if (adminId) {
      loadBusinessProfile();
      loadBusinessServices();
    }
  }, [adminId]);

  const loadBusinessProfile = async () => {
    try {
      const response = await fetch(`http://localhost:7071/api/GetBusinessProfile?adminId=${adminId}`);
      
      if (response.ok) {
        const data = await response.json();
        console.log('✅ Perfil de negocio cargado:', data);
        setBusiness(data);
      } else {
        const errorText = await response.text();
        console.error('❌ Error cargando perfil:', errorText);
        setError('No se pudo cargar el perfil del negocio');
      }
    } catch (error) {
      console.error('💥 Excepción cargando perfil:', error);
      setError('Error de conexión');
    }
  };

  const loadBusinessServices = async () => {
    try {
      const response = await fetch('http://localhost:7071/api/GetAllServices');
      
      if (response.ok) {
        const allServices = await response.json();
        // Filtrar solo servicios de este administrador
        const businessServices = allServices.filter((service: Service) => 
          service.isActive && (service as any).createdByUserId === adminId
        );
        console.log('✅ Servicios del negocio cargados:', businessServices);
        setServices(businessServices);
      } else {
        console.error('❌ Error cargando servicios');
      }
    } catch (error) {
      console.error('💥 Excepción cargando servicios:', error);
    } finally {
      setLoading(false);
    }
  };

  const getWorkingDaysText = (workingDays: string) => {
    const days = ['Domingo', 'Lunes', 'Martes', 'Miércoles', 'Jueves', 'Viernes', 'Sábado'];
    const workingDayNumbers = workingDays.split(',').map(d => parseInt(d.trim()));
    return workingDayNumbers.map(day => days[day]).join(', ');
  };

  const formatTime = (timeString: string) => {
    try {
      const time = new Date(`1970-01-01T${timeString}`);
      return time.toLocaleTimeString('es-ES', { 
        hour: '2-digit', 
        minute: '2-digit',
        hour12: false 
      });
    } catch {
      return timeString;
    }
  };

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'EUR'
    }).format(price);
  };

  const parseDuration = (duration: string) => {
    try {
      // Assuming duration is in format "HH:mm:ss"
      const parts = duration.split(':');
      const hours = parseInt(parts[0]);
      const minutes = parseInt(parts[1]);
      
      if (hours > 0) {
        return `${hours}h ${minutes}min`;
      } else {
        return `${minutes}min`;
      }
    } catch {
      return duration;
    }
  };

  const getServicesByCategory = () => {
    const categories = services.reduce((acc, service) => {
      if (!acc[service.category]) {
        acc[service.category] = [];
      }
      acc[service.category].push(service);
      return acc;
    }, {} as Record<string, Service[]>);
    
    return categories;
  };

  if (loading) {
    return (
      <div className="business-profile-page">
        <div className="loading-container">
          <div className="loading-spinner"></div>
          <p>Cargando perfil del negocio...</p>
        </div>
      </div>
    );
  }

  if (error || !business) {
    return (
      <div className="business-profile-page">
        <div className="error-container">
          <h2>❌ Error</h2>
          <p>{error || 'No se pudo encontrar el negocio'}</p>
          <Link to="/businesses" className="btn btn-primary">
            ← Volver a la lista
          </Link>
        </div>
      </div>
    );
  }

  const servicesByCategory = getServicesByCategory();

  return (
    <div className="business-profile-page">
      {/* Hero Section */}
      <div className="business-hero" style={{ background: `linear-gradient(135deg, ${business.primaryColor}, ${business.secondaryColor})` }}>
        <div className="business-hero-content">
          <div className="business-hero-info">
            {business.logo ? (
              <img src={business.logo} alt={business.businessName} className="business-hero-logo" />
            ) : (
              <div className="business-hero-logo-placeholder" style={{ backgroundColor: 'rgba(255,255,255,0.2)' }}>
                {business.businessName.charAt(0).toUpperCase()}
              </div>
            )}
            <div className="business-hero-text">
              <h1>{business.businessName}</h1>
              <p className="business-type">{business.businessType}</p>
              <p className="business-admin">👤 Dirigido por {business.admin.name}</p>
            </div>
          </div>
          <div className="business-hero-actions">
            <Link 
              to={`/booking/${business.adminId}`}
              className="btn btn-hero"
            >
              📅 Agendar Cita
            </Link>
          </div>
        </div>
      </div>

      <div className="business-profile-container">
        {/* Información del negocio */}
        <div className="business-info-section">
          <div className="info-grid">
            <div className="info-card">
              <h3>📋 Descripción</h3>
              <p>{business.description}</p>
            </div>

            <div className="info-card">
              <h3>📍 Ubicación y Contacto</h3>
              <div className="contact-details">
                {business.address && (
                  <div className="contact-item">
                    <span className="contact-icon">📍</span>
                    <span>{business.address}</span>
                  </div>
                )}
                {business.phone && (
                  <div className="contact-item">
                    <span className="contact-icon">📞</span>
                    <span>{business.phone}</span>
                  </div>
                )}
                {business.email && (
                  <div className="contact-item">
                    <span className="contact-icon">✉️</span>
                    <span>{business.email}</span>
                  </div>
                )}
                {business.website && (
                  <div className="contact-item">
                    <span className="contact-icon">🌐</span>
                    <a href={business.website} target="_blank" rel="noopener noreferrer">
                      {business.website}
                    </a>
                  </div>
                )}
              </div>
            </div>

            <div className="info-card">
              <h3>🕒 Horarios de Atención</h3>
              <div className="schedule-info">
                <p><strong>Días:</strong> {getWorkingDaysText(business.workingDays)}</p>
                <p><strong>Horario:</strong> {formatTime(business.startTime)} - {formatTime(business.endTime)}</p>
                <p><strong>Duración por cita:</strong> {business.slotDurationMinutes} minutos</p>
                {business.breakTimeMinutes > 0 && (
                  <p><strong>Tiempo de descanso:</strong> {business.breakTimeMinutes} minutos</p>
                )}
              </div>
            </div>

            <div className="info-card">
              <h3>💳 Políticas</h3>
              <div className="policies-info">
                <div className="policy-item">
                  <span className="policy-icon">💰</span>
                  <span>
                    {business.allowOnlinePayments ? 'Acepta pagos online' : 'Solo pagos presenciales'}
                  </span>
                </div>
                {business.requireAdvancePayment && (
                  <div className="policy-item">
                    <span className="policy-icon">💵</span>
                    <span>Requiere seña del {business.advancePaymentPercentage}%</span>
                  </div>
                )}
                <div className="policy-item">
                  <span className="policy-icon">❌</span>
                  <span>
                    {business.allowCancellation 
                      ? `Cancelación permitida hasta ${business.cancellationHours}h antes`
                      : 'No se permiten cancelaciones'
                    }
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Servicios */}
        <div className="services-section">
          <div className="section-header">
            <h2>🛍️ Servicios Disponibles</h2>
            <p>Conoce todos los servicios que ofrecemos</p>
          </div>

          {Object.keys(servicesByCategory).length === 0 ? (
            <div className="no-services">
              <h3>📝 No hay servicios disponibles</h3>
              <p>Este negocio aún no ha publicado servicios.</p>
            </div>
          ) : (
            <div className="services-by-category">
              {Object.entries(servicesByCategory).map(([category, categoryServices]) => (
                <div key={category} className="category-section">
                  <h3 className="category-title">{category}</h3>
                  <div className="services-grid">
                    {categoryServices.map(service => (
                      <div key={service.id} className="service-card">
                        {service.imageUrl && (
                          <img src={service.imageUrl} alt={service.name} className="service-image" />
                        )}
                        <div className="service-content">
                          <h4 className="service-name">{service.name}</h4>
                          <p className="service-description">{service.description}</p>
                          <div className="service-details">
                            <span className="service-price">{formatPrice(service.price)}</span>
                            <span className="service-duration">⏱️ {parseDuration(service.duration)}</span>
                          </div>
                          <span className="service-type" style={{ color: business.primaryColor }}>
                            {service.serviceType}
                          </span>
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        {/* Call to Action */}
        <div className="cta-section" style={{ background: `linear-gradient(135deg, ${business.primaryColor}, ${business.secondaryColor})` }}>
          <div className="cta-content">
            <h2>¿Listo para agendar tu cita?</h2>
            <p>Reserva tu horario de forma rápida y sencilla</p>
            <Link 
              to={`/booking/${business.adminId}`}
              className="btn btn-cta"
            >
              📅 Agendar Ahora
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default BusinessProfilePage;
