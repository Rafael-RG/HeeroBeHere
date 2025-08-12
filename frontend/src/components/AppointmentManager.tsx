import React, { useState, useEffect } from 'react';
import './AppointmentManager.css';

interface Appointment {
  id: string;
  userId: string;
  userName: string;
  userEmail: string;
  serviceId: string;
  serviceName: string;
  appointmentDate: string;
  status: string;
  notes: string;
  createdAt: string;
  updatedAt: string;
}

interface AppointmentManagerProps {
  adminId: string;
}

const AppointmentManager: React.FC<AppointmentManagerProps> = ({ adminId }) => {
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>('');
  const [filter, setFilter] = useState<string>('all');
  const [sortBy, setSortBy] = useState<string>('date');

  useEffect(() => {
    loadAppointments();
  }, [adminId]);

  const loadAppointments = async () => {
    try {
      setLoading(true);
      const response = await fetch(`/api/GetAdminAppointments?adminId=${adminId}`);
      if (response.ok) {
        const data = await response.json();
        setAppointments(data);
      } else {
        setError('Error al cargar las citas');
      }
    } catch (error) {
      setError('Error al cargar las citas');
    } finally {
      setLoading(false);
    }
  };

  const updateAppointmentStatus = async (appointmentId: string, newStatus: string) => {
    try {
      setLoading(true);
      const response = await fetch('/api/UpdateAppointmentStatus', {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          appointmentId,
          adminId,
          status: newStatus
        })
      });

      if (response.ok) {
        // Actualizar el estado local
        setAppointments(prev => 
          prev.map(apt => 
            apt.id === appointmentId 
              ? { ...apt, status: newStatus, updatedAt: new Date().toISOString() }
              : apt
          )
        );
      } else {
        setError('Error al actualizar el estado de la cita');
      }
    } catch (error) {
      setError('Error al actualizar el estado de la cita');
    } finally {
      setLoading(false);
    }
  };

  const getFilteredAndSortedAppointments = () => {
    let filtered = appointments;

    // Aplicar filtro
    if (filter !== 'all') {
      filtered = appointments.filter(apt => apt.status.toLowerCase() === filter);
    }

    // Aplicar ordenamiento
    return filtered.sort((a, b) => {
      switch (sortBy) {
        case 'date':
          return new Date(b.appointmentDate).getTime() - new Date(a.appointmentDate).getTime();
        case 'status':
          return a.status.localeCompare(b.status);
        case 'service':
          return a.serviceName.localeCompare(b.serviceName);
        case 'customer':
          return a.userName.localeCompare(b.userName);
        default:
          return 0;
      }
    });
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('es-ES', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'confirmed':
        return '#28a745';
      case 'completed':
        return '#17a2b8';
      case 'cancelled':
        return '#dc3545';
      case 'pending':
        return '#ffc107';
      default:
        return '#6c757d';
    }
  };

  const getStatusText = (status: string) => {
    switch (status.toLowerCase()) {
      case 'confirmed':
        return 'Confirmada';
      case 'completed':
        return 'Completada';
      case 'cancelled':
        return 'Cancelada';
      case 'pending':
        return 'Pendiente';
      default:
        return status;
    }
  };

  const filteredAppointments = getFilteredAndSortedAppointments();

  return (
    <div className="appointment-manager">
      <div className="manager-header">
        <h2>Gestión de Citas</h2>
        <button onClick={loadAppointments} className="refresh-btn">
          🔄 Actualizar
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      <div className="filters-section">
        <div className="filter-group">
          <label>Filtrar por estado:</label>
          <select value={filter} onChange={(e) => setFilter(e.target.value)}>
            <option value="all">Todas</option>
            <option value="confirmed">Confirmadas</option>
            <option value="pending">Pendientes</option>
            <option value="completed">Completadas</option>
            <option value="cancelled">Canceladas</option>
          </select>
        </div>

        <div className="filter-group">
          <label>Ordenar por:</label>
          <select value={sortBy} onChange={(e) => setSortBy(e.target.value)}>
            <option value="date">Fecha</option>
            <option value="status">Estado</option>
            <option value="service">Servicio</option>
            <option value="customer">Cliente</option>
          </select>
        </div>
      </div>

      {loading && <div className="loading">Cargando...</div>}

      <div className="appointments-list">
        {filteredAppointments.length === 0 ? (
          <div className="no-appointments">
            <p>No hay citas {filter !== 'all' ? `${getStatusText(filter).toLowerCase()}` : ''}</p>
          </div>
        ) : (
          filteredAppointments.map(appointment => (
            <div key={appointment.id} className="appointment-card">
              <div className="appointment-header">
                <div className="appointment-info">
                  <h3>{appointment.serviceName}</h3>
                  <p className="appointment-date">{formatDate(appointment.appointmentDate)}</p>
                </div>
                <div 
                  className="appointment-status"
                  style={{ backgroundColor: getStatusColor(appointment.status) }}
                >
                  {getStatusText(appointment.status)}
                </div>
              </div>

              <div className="appointment-details">
                <div className="customer-info">
                  <p><strong>Cliente:</strong> {appointment.userName}</p>
                  <p><strong>Email:</strong> {appointment.userEmail}</p>
                  {appointment.notes && (
                    <p><strong>Notas:</strong> {appointment.notes}</p>
                  )}
                </div>

                <div className="appointment-actions">
                  <select 
                    value={appointment.status}
                    onChange={(e) => updateAppointmentStatus(appointment.id, e.target.value)}
                    className="status-select"
                  >
                    <option value="Pending">Pendiente</option>
                    <option value="Confirmed">Confirmada</option>
                    <option value="Completed">Completada</option>
                    <option value="Cancelled">Cancelada</option>
                  </select>
                </div>
              </div>

              <div className="appointment-footer">
                <small>
                  Creada: {formatDate(appointment.createdAt)}
                  {appointment.updatedAt !== appointment.createdAt && (
                    <> • Actualizada: {formatDate(appointment.updatedAt)}</>
                  )}
                </small>
              </div>
            </div>
          ))
        )}
      </div>

      <div className="appointments-summary">
        <h3>Resumen</h3>
        <div className="summary-stats">
          <div className="stat-item">
            <span className="stat-number">{appointments.length}</span>
            <span className="stat-label">Total</span>
          </div>
          <div className="stat-item">
            <span className="stat-number">
              {appointments.filter(a => a.status === 'Confirmed').length}
            </span>
            <span className="stat-label">Confirmadas</span>
          </div>
          <div className="stat-item">
            <span className="stat-number">
              {appointments.filter(a => a.status === 'Pending').length}
            </span>
            <span className="stat-label">Pendientes</span>
          </div>
          <div className="stat-item">
            <span className="stat-number">
              {appointments.filter(a => a.status === 'Completed').length}
            </span>
            <span className="stat-label">Completadas</span>
          </div>
        </div>
      </div>
    </div>
  );
};

export default AppointmentManager;
