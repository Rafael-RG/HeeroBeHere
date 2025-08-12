import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import AppointmentManager from '../components/AppointmentManager';
import AdminProfile from '../components/AdminProfile';
import AdminCustomers from '../components/AdminCustomers';
import AdminAnalytics from '../components/AdminAnalytics';
import AdminSettings from '../components/AdminSettings';
import { adminService } from '../services/adminService';
import type { BusinessProfile } from '../services/adminService';
import '../components/AdminDashboard.css';

interface Service {
  id: string;
  name: string;
  description: string;
  price: number;
  durationMinutes: number;
  isActive: boolean;
  createdAt: string;
}

interface AdminStats {
  totalServices: number;
  totalAppointments: number;
  activeSubscriptions: number;
}

const AdminDashboard: React.FC = () => {
  const [services, setServices] = useState<Service[]>([]);
  const [stats, setStats] = useState<AdminStats | null>(null);
  const [businessProfiles, setBusinessProfiles] = useState<BusinessProfile[]>([]);
  const [selectedBusinessId, setSelectedBusinessId] = useState<string>('');
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [editingService, setEditingService] = useState<Service | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [activeTab, setActiveTab] = useState('profile');
  const [userId, setUserId] = useState<string>('');
  const navigate = useNavigate();

  // Form state
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    price: '',
    durationMinutes: ''
  });

  // Verificar si el usuario es admin
  useEffect(() => {
    const user = localStorage.getItem('user');
    if (!user) {
      navigate('/login');
      return;
    }

    const userData = JSON.parse(user);
    if (!userData.isAdmin) {
      navigate('/');
      return;
    }

    setUserId(userData.id);
    loadAdminData(userData.id);
  }, [navigate]);

  const loadAdminData = async (adminId: string) => {
    try {
      setLoading(true);
      
      // Cargar perfiles de negocio del admin
      const profilesData = await adminService.getAllBusinessProfiles();
      const adminProfiles = profilesData.filter(profile => profile.admin.id === adminId);
      setBusinessProfiles(adminProfiles);
      
      // Seleccionar el primer negocio por defecto
      if (adminProfiles.length > 0 && !selectedBusinessId) {
        setSelectedBusinessId(adminProfiles[0].id);
      }
      
      // Cargar servicios del admin (mantener funcionalidad existente)
      const servicesResponse = await fetch(`http://localhost:7071/api/GetAdminServices?adminId=${adminId}`);
      if (servicesResponse.ok) {
        const servicesData = await servicesResponse.json();
        setServices(servicesData);
      }

      // Cargar estadísticas del admin
      const statsResponse = await fetch(`http://localhost:7071/api/GetAdminStats?adminId=${adminId}`);
      if (statsResponse.ok) {
        const statsData = await statsResponse.json();
        setStats(statsData);
      }

    } catch (err) {
      setError('Error cargando datos del administrador');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleCreateService = async (e: React.FormEvent) => {
    e.preventDefault();
    const user = JSON.parse(localStorage.getItem('user') || '{}');

    try {
      const response = await fetch('http://localhost:7071/api/CreateService', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          adminId: user.id,
          name: formData.name,
          description: formData.description,
          price: parseFloat(formData.price),
          durationMinutes: parseInt(formData.durationMinutes)
        }),
      });

      if (response.ok) {
        setShowCreateForm(false);
        setFormData({ name: '', description: '', price: '', durationMinutes: '' });
        loadAdminData(user.id);
      } else {
        const errorText = await response.text();
        setError(errorText);
      }
    } catch (err) {
      setError('Error creando servicio');
      console.error(err);
    }
  };

  const handleUpdateService = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!editingService) return;

    const user = JSON.parse(localStorage.getItem('user') || '{}');

    try {
      const response = await fetch('http://localhost:7071/api/UpdateService', {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          adminId: user.id,
          serviceId: editingService.id,
          name: formData.name,
          description: formData.description,
          price: parseFloat(formData.price),
          durationMinutes: parseInt(formData.durationMinutes)
        }),
      });

      if (response.ok) {
        setEditingService(null);
        setFormData({ name: '', description: '', price: '', durationMinutes: '' });
        loadAdminData(user.id);
      } else {
        const errorText = await response.text();
        setError(errorText);
      }
    } catch (err) {
      setError('Error actualizando servicio');
      console.error(err);
    }
  };

  const handleDeleteService = async (serviceId: string) => {
    if (!window.confirm('¿Estás seguro de que deseas eliminar este servicio?')) return;

    const user = JSON.parse(localStorage.getItem('user') || '{}');

    try {
      const response = await fetch(`http://localhost:7071/api/DeleteService?adminId=${user.id}&serviceId=${serviceId}`, {
        method: 'DELETE',
      });

      if (response.ok) {
        loadAdminData(user.id);
      } else {
        const errorText = await response.text();
        setError(errorText);
      }
    } catch (err) {
      setError('Error eliminando servicio');
      console.error(err);
    }
  };

  const startEditing = (service: Service) => {
    setEditingService(service);
    setFormData({
      name: service.name,
      description: service.description,
      price: service.price.toString(),
      durationMinutes: service.durationMinutes.toString()
    });
    setShowCreateForm(false);
  };

  const cancelEditing = () => {
    setEditingService(null);
    setFormData({ name: '', description: '', price: '', durationMinutes: '' });
  };

  const handleLogout = () => {
    localStorage.removeItem('user');
    navigate('/');
  };

  if (loading) {
    return <div className="loading">Cargando dashboard de administrador...</div>;
  }

  return (
    <div className="admin-dashboard">
      <header className="dashboard-header">
        <h1>Panel de Administrador</h1>
        <div className="header-actions">
          <button onClick={() => navigate('/')} className="btn btn-secondary">
            Ver sitio público
          </button>
          <button onClick={handleLogout} className="btn btn-danger">
            Cerrar sesión
          </button>
        </div>
      </header>

      {error && <div className="error-message">{error}</div>}

      {/* Estadísticas */}
      {stats && (
        <div className="stats-container">
          <div className="stat-card">
            <h3>Mis Servicios</h3>
            <p className="stat-number">{stats.totalServices}</p>
          </div>
          <div className="stat-card">
            <h3>Citas Totales</h3>
            <p className="stat-number">{stats.totalAppointments}</p>
          </div>
          <div className="stat-card">
            <h3>Suscripciones Activas</h3>
            <p className="stat-number">{stats.activeSubscriptions}</p>
          </div>
        </div>
      )}

      {/* Tabs de navegación */}
      <div className="tabs-container">
        <button 
          className={`tab-button ${activeTab === 'profile' ? 'active' : ''}`}
          onClick={() => setActiveTab('profile')}
        >
          👤 Perfil
        </button>
        <button 
          className={`tab-button ${activeTab === 'customers' ? 'active' : ''}`}
          onClick={() => setActiveTab('customers')}
        >
          👥 Clientes
        </button>
        <button 
          className={`tab-button ${activeTab === 'analytics' ? 'active' : ''}`}
          onClick={() => setActiveTab('analytics')}
        >
          📊 Análisis
        </button>
        <button 
          className={`tab-button ${activeTab === 'settings' ? 'active' : ''}`}
          onClick={() => setActiveTab('settings')}
        >
          ⚙️ Configuraciones
        </button>
        <button 
          className={`tab-button ${activeTab === 'services' ? 'active' : ''}`}
          onClick={() => setActiveTab('services')}
        >
          🛎️ Mis Servicios
        </button>
        <button 
          className={`tab-button ${activeTab === 'appointments' ? 'active' : ''}`}
          onClick={() => setActiveTab('appointments')}
        >
          📅 Gestión de Citas
        </button>
        <button 
          className={`tab-button ${activeTab === 'bookings' ? 'active' : ''}`}
          onClick={() => setActiveTab('bookings')}
        >
          🔗 Página de Reservas
        </button>
      </div>

      {/* Contenido de las tabs */}
      <div className="tab-content">
        {activeTab === 'profile' && userId && (
          <AdminProfile userId={userId} />
        )}
        
        {activeTab === 'customers' && selectedBusinessId && (
          <AdminCustomers businessId={selectedBusinessId} />
        )}
        
        {activeTab === 'analytics' && selectedBusinessId && (
          <AdminAnalytics businessId={selectedBusinessId} />
        )}
        
        {activeTab === 'settings' && selectedBusinessId && (
          <AdminSettings businessId={selectedBusinessId} />
        )}

        {/* Mensaje si no hay negocio seleccionado */}
        {(activeTab === 'customers' || activeTab === 'analytics' || activeTab === 'settings') && !selectedBusinessId && (
          <div className="no-business-selected">
            <h3>No hay negocio seleccionado</h3>
            <p>Necesitas tener un perfil de negocio configurado para acceder a esta sección.</p>
            <button onClick={() => setActiveTab('profile')} className="btn btn-primary">
              Ir a Perfil
            </button>
          </div>
        )}

        {activeTab === 'services' && (
          <>
            {/* Botón para crear servicio */}
            <div className="actions-container">
              <button 
                onClick={() => {
                  setShowCreateForm(true);
                  setEditingService(null);
                  setFormData({ name: '', description: '', price: '', durationMinutes: '' });
                }}
                className="btn btn-primary"
              >
                + Crear Nuevo Servicio
              </button>
            </div>

      {/* Formulario para crear/editar servicio */}
      {(showCreateForm || editingService) && (
        <div className="service-form-container">
          <form onSubmit={editingService ? handleUpdateService : handleCreateService}>
            <h3>{editingService ? 'Editar Servicio' : 'Crear Nuevo Servicio'}</h3>
            
            <div className="form-group">
              <label htmlFor="name">Nombre del Servicio:</label>
              <input
                type="text"
                id="name"
                name="name"
                value={formData.name}
                onChange={handleInputChange}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="description">Descripción:</label>
              <textarea
                id="description"
                name="description"
                value={formData.description}
                onChange={handleInputChange}
                required
                rows={3}
              />
            </div>

            <div className="form-group">
              <label htmlFor="price">Precio (€):</label>
              <input
                type="number"
                id="price"
                name="price"
                value={formData.price}
                onChange={handleInputChange}
                step="0.01"
                min="0"
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="durationMinutes">Duración (minutos):</label>
              <input
                type="number"
                id="durationMinutes"
                name="durationMinutes"
                value={formData.durationMinutes}
                onChange={handleInputChange}
                min="1"
                required
              />
            </div>

            <div className="form-actions">
              <button type="submit" className="btn btn-primary">
                {editingService ? 'Actualizar' : 'Crear'} Servicio
              </button>
              <button 
                type="button" 
                onClick={() => {
                  setShowCreateForm(false);
                  cancelEditing();
                }}
                className="btn btn-secondary"
              >
                Cancelar
              </button>
            </div>
          </form>
        </div>
      )}

            {/* Lista de servicios */}
            <div className="services-container">
              <h2>Mis Servicios ({services.length})</h2>
              
              {services.length === 0 ? (
                <p>No has creado ningún servicio todavía.</p>
              ) : (
                <div className="services-grid">
                  {services.map(service => (
                    <div key={service.id} className="service-card">
                      <h3>{service.name}</h3>
                      <p className="service-description">{service.description}</p>
                      <div className="service-details">
                        <span className="price">€{service.price}</span>
                        <span className="duration">{service.durationMinutes} min</span>
                      </div>
                      <div className="service-status">
                        <span className={`status ${service.isActive ? 'active' : 'inactive'}`}>
                          {service.isActive ? 'Activo' : 'Inactivo'}
                        </span>
                      </div>
                      <div className="service-actions">
                        <button 
                          onClick={() => startEditing(service)}
                          className="btn btn-sm btn-secondary"
                        >
                          Editar
                        </button>
                        <button 
                          onClick={() => handleDeleteService(service.id)}
                          className="btn btn-sm btn-danger"
                        >
                          Eliminar
                        </button>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </>
        )}

        {activeTab === 'appointments' && userId && (
          <AppointmentManager adminId={userId} />
        )}

        {activeTab === 'bookings' && (
          <div className="booking-info-container">
            <h2>Tu Página de Reservas</h2>
            <div className="booking-url-card">
              <h3>URL de Reservas</h3>
              <p>Comparte esta URL con tus clientes para que puedan reservar citas:</p>
              <div className="url-container">
                <code className="booking-url">
                  {window.location.origin}/booking/{userId}
                </code>
                <button 
                  onClick={() => navigator.clipboard.writeText(`${window.location.origin}/booking/${userId}`)}
                  className="btn btn-secondary btn-sm"
                >
                  Copiar URL
                </button>
              </div>
              <div className="booking-actions">
                <button 
                  onClick={() => window.open(`/booking/${userId}`, '_blank')}
                  className="btn btn-primary"
                >
                  Ver Página de Reservas
                </button>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default AdminDashboard;
