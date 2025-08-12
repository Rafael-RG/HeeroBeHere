import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useUser } from '../contexts/UserContext';
import './MyAppointmentsPage.css';

interface Appointment {
  id: string;
  serviceId: string;
  serviceName: string;
  appointmentDate: string;
  status: string;
  notes: string;
  createdAt: string;
  service?: {
    name: string;
    description: string;
    price: number;
    duration: number;
    category: string;
  };
}

interface User {
  id: string;
  username: string;
  email: string;
  isAdmin: boolean;
}

const MyAppointmentsPage: React.FC = () => {
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>('');
  const { user, checkSession } = useUser();

  useEffect(() => {
    // El UserContext ya maneja la verificación de sesión automáticamente
    checkSession();
  }, [checkSession]);

  useEffect(() => {
    if (user) {
      loadUserAppointments();
    }
  }, [user]);

  const loadUserAppointments = async () => {
    if (!user) return;

    try {
      setLoading(true);
      setError('');
      
      console.log('📅 Cargando citas para usuario:', user.id);
      
      const response = await fetch(`http://localhost:7071/api/GetUserAppointments?userId=${user.id}`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
        }
      });

      if (response.ok) {
        const appointmentsData = await response.json();
        console.log('✅ Citas cargadas:', appointmentsData);
        
        // Enriquecer con información del servicio
        const enrichedAppointments = await enrichAppointmentsWithServiceInfo(appointmentsData);
        setAppointments(enrichedAppointments);
      } else {
        const errorText = await response.text();
        console.error('❌ Error cargando citas:', errorText);
        setError('Error al cargar las citas');
      }
    } catch (error) {
      console.error('💥 Excepción cargando citas:', error);
      setError('Error al cargar las citas');
    } finally {
      setLoading(false);
    }
  };

  const enrichAppointmentsWithServiceInfo = async (appointments: Appointment[]) => {
    try {
      // Cargar información de todos los servicios
      const servicesResponse = await fetch('http://localhost:7071/api/GetAllServices');
      if (servicesResponse.ok) {
        const services = await servicesResponse.json();
        
        // Mapear citas con información del servicio
        return appointments.map(appointment => {
          const service = services.find((s: any) => s.id === appointment.serviceId);
          return {
            ...appointment,
            serviceName: service?.name || 'Servicio no encontrado',
            service: service
          };
        });
      }
    } catch (error) {
      console.error('Error enriching appointments:', error);
    }
    
    return appointments;
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('es-ES', { 
      weekday: 'long',
      year: 'numeric', 
      month: 'long', 
      day: 'numeric'
    });
  };

  const formatTime = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleTimeString('es-ES', { 
      hour: '2-digit', 
      minute: '2-digit' 
    });
  };

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'EUR'
    }).format(price);
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'pending':
      case 'pendiente':
        return 'status-pending';
      case 'confirmed':
      case 'confirmada':
        return 'status-confirmed';
      case 'completed':
      case 'completada':
        return 'status-completed';
      case 'cancelled':
      case 'cancelada':
        return 'status-cancelled';
      default:
        return 'status-pending';
    }
  };

  const getStatusText = (status: string) => {
    switch (status.toLowerCase()) {
      case 'pending':
        return 'Pendiente';
      case 'confirmed':
        return 'Confirmada';
      case 'completed':
        return 'Completada';
      case 'cancelled':
        return 'Cancelada';
      default:
        return status;
    }
  };

  const sortedAppointments = appointments.sort((a, b) => 
    new Date(b.appointmentDate).getTime() - new Date(a.appointmentDate).getTime()
  );

  const upcomingAppointments = sortedAppointments.filter(apt => 
    new Date(apt.appointmentDate) >= new Date()
  );

  const pastAppointments = sortedAppointments.filter(apt => 
    new Date(apt.appointmentDate) < new Date()
  );

  if (!user) {
    return (
      <div className="my-appointments-page">
        <div className="appointments-container">
          <div className="auth-required">
            <h1>🔒 Acceso Requerido</h1>
            <p>Necesitas iniciar sesión para ver tus citas.</p>
            <div className="auth-actions">
              <Link to="/booking" className="btn-primary">
                Hacer una Reserva
              </Link>
              <button 
                onClick={checkSession}
                className="btn-secondary"
              >
                Verificar Sesión
              </button>
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="my-appointments-page">
      <div className="appointments-container">
        <div className="page-header">
          <h1>📅 Mis Citas</h1>
          <div className="user-info">
            <span className="welcome-text">Bienvenido, <strong>{user.username}</strong></span>
            <span className="user-email">({user.email})</span>
          </div>
        </div>

        {error && <div className="error-message">{error}</div>}
        {loading && <div className="loading">Cargando tus citas...</div>}

        <div className="appointments-actions">
          <Link to="/booking" className="btn-primary">
            ➕ Nueva Reserva
          </Link>
          <button 
            onClick={loadUserAppointments}
            className="btn-secondary"
            disabled={loading}
          >
            🔄 Actualizar
          </button>
        </div>

        {!loading && appointments.length === 0 && (
          <div className="no-appointments">
            <h3>📝 No tienes citas programadas</h3>
            <p>¡Es un buen momento para hacer tu primera reserva!</p>
            <Link to="/booking" className="btn-primary">
              Hacer una Reserva
            </Link>
          </div>
        )}

        {upcomingAppointments.length > 0 && (
          <div className="appointments-section">
            <h2>🗓️ Próximas Citas ({upcomingAppointments.length})</h2>
            <div className="appointments-grid">
              {upcomingAppointments.map(appointment => (
                <div key={appointment.id} className="appointment-card upcoming">
                  <div className="appointment-header">
                    <h3 className="service-name">{appointment.serviceName}</h3>
                    <span className={`status-badge ${getStatusColor(appointment.status)}`}>
                      {getStatusText(appointment.status)}
                    </span>
                  </div>
                  
                  <div className="appointment-details">
                    <div className="detail-row">
                      <span className="detail-label">📅 Fecha:</span>
                      <span className="detail-value">{formatDate(appointment.appointmentDate)}</span>
                    </div>
                    <div className="detail-row">
                      <span className="detail-label">⏰ Hora:</span>
                      <span className="detail-value">{formatTime(appointment.appointmentDate)}</span>
                    </div>
                    {appointment.service && (
                      <>
                        <div className="detail-row">
                          <span className="detail-label">⏱️ Duración:</span>
                          <span className="detail-value">{appointment.service.duration} minutos</span>
                        </div>
                        <div className="detail-row">
                          <span className="detail-label">💰 Precio:</span>
                          <span className="detail-value">{formatPrice(appointment.service.price)}</span>
                        </div>
                        <div className="detail-row">
                          <span className="detail-label">🏷️ Categoría:</span>
                          <span className="detail-value">{appointment.service.category}</span>
                        </div>
                      </>
                    )}
                    {appointment.notes && (
                      <div className="detail-row">
                        <span className="detail-label">📝 Notas:</span>
                        <span className="detail-value">{appointment.notes}</span>
                      </div>
                    )}
                  </div>
                  
                  <div className="appointment-footer">
                    <small className="created-date">
                      Reservada el {formatDate(appointment.createdAt)}
                    </small>
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}

        {pastAppointments.length > 0 && (
          <div className="appointments-section">
            <h2>📚 Historial de Citas ({pastAppointments.length})</h2>
            <div className="appointments-grid">
              {pastAppointments.map(appointment => (
                <div key={appointment.id} className="appointment-card past">
                  <div className="appointment-header">
                    <h3 className="service-name">{appointment.serviceName}</h3>
                    <span className={`status-badge ${getStatusColor(appointment.status)}`}>
                      {getStatusText(appointment.status)}
                    </span>
                  </div>
                  
                  <div className="appointment-details">
                    <div className="detail-row">
                      <span className="detail-label">📅 Fecha:</span>
                      <span className="detail-value">{formatDate(appointment.appointmentDate)}</span>
                    </div>
                    <div className="detail-row">
                      <span className="detail-label">⏰ Hora:</span>
                      <span className="detail-value">{formatTime(appointment.appointmentDate)}</span>
                    </div>
                    {appointment.service && (
                      <>
                        <div className="detail-row">
                          <span className="detail-label">⏱️ Duración:</span>
                          <span className="detail-value">{appointment.service.duration} minutos</span>
                        </div>
                        <div className="detail-row">
                          <span className="detail-label">💰 Precio:</span>
                          <span className="detail-value">{formatPrice(appointment.service.price)}</span>
                        </div>
                      </>
                    )}
                    {appointment.notes && (
                      <div className="detail-row">
                        <span className="detail-label">📝 Notas:</span>
                        <span className="detail-value">{appointment.notes}</span>
                      </div>
                    )}
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default MyAppointmentsPage;
