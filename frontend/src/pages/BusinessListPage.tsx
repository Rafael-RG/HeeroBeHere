import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import './BusinessListPage.css';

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
  admin: {
    id: string;
    name: string;
    email: string;
  };
}

const BusinessListPage: React.FC = () => {
  const [businesses, setBusinesses] = useState<BusinessProfile[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string>('');
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedType, setSelectedType] = useState<string>('');

  // Tipos de negocio disponibles (dinámico basado en los datos + estáticos)
  const staticBusinessTypes = [
    'Salud',
    'Belleza',
    'Asesoría',
    'Fitness',
    'Educación',
    'Tecnología',
    'Consultoría',
    'Servicios Profesionales',
    'Médico',
    'Dental',
    'Psicología',
    'Masajes',
    'Spa',
    'Peluquería',
    'Barbería',
    'Uñas',
    'Maquillaje',
    'Nutrición',
    'Fisioterapia',
    'Veterinaria',
    'Legal',
    'Contabilidad',
    'Inmobiliaria',
    'Fotografía',
    'Diseño',
    'Reparaciones',
    'Limpieza',
    'Otros'
  ];

  // Combinar tipos estáticos con tipos encontrados en los datos
  const dynamicTypes = Array.from(new Set(businesses.map(b => b.businessType).filter(Boolean)));
  const allTypes = Array.from(new Set([...staticBusinessTypes, ...dynamicTypes]));
  const businessTypes = allTypes.sort();

  useEffect(() => {
    loadBusinesses();
  }, []);

  const loadBusinesses = async () => {
    try {
      setLoading(true);
      setError('');
      
      const response = await fetch('http://localhost:7071/api/GetAllBusinessProfiles');
      
      if (response.ok) {
        const data = await response.json();
        console.log('✅ Negocios cargados:', data.length, 'elementos');
        
        // Verificar si data es un array
        if (Array.isArray(data)) {
          setBusinesses(data);
        } else if (data && typeof data === 'object') {
          // Si viene un solo objeto, lo convertimos a array
          setBusinesses([data]);
        } else {
          setBusinesses([]);
        }
      } else {
        const errorText = await response.text();
        console.error('❌ Error cargando negocios:', errorText);
        setError('Error al cargar los negocios');
      }
    } catch (error) {
      console.error('💥 Excepción cargando negocios:', error);
      setError('Error de conexión');
    } finally {
      setLoading(false);
    }
  };

  const getWorkingDaysText = (workingDays: string) => {
    if (!workingDays) return 'No especificado';
    
    const days = ['Dom', 'Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb'];
    try {
      const workingDayNumbers = workingDays.split(',').map(d => parseInt(d.trim()));
      return workingDayNumbers.map(day => days[day] || '?').join(', ');
    } catch {
      return workingDays;
    }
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

  const filteredBusinesses = businesses.filter(business => {
    const searchLower = searchTerm.toLowerCase();
    
    const matchesSearch = !searchTerm || 
      (business.businessName && business.businessName.toLowerCase().includes(searchLower)) ||
      (business.description && business.description.toLowerCase().includes(searchLower)) ||
      (business.admin && business.admin.name && business.admin.name.toLowerCase().includes(searchLower)) ||
      (business.businessType && business.businessType.toLowerCase().includes(searchLower));
    
    const matchesType = selectedType === '' || business.businessType === selectedType;
    
    return matchesSearch && matchesType;
  });

  if (loading) {
    return (
      <div className="business-list-page">
        <div className="loading-container">
          <div className="loading-spinner"></div>
          <p>Cargando negocios...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="business-list-page">
      <div className="business-list-container">
        <div className="page-header">
          <h1>🏢 Negocios Disponibles</h1>
          <p>Encuentra el profesional perfecto para tus necesidades</p>
        </div>

        {/* Filtros */}
        <div className="filters-section">
          <div className="search-filter">
            <input
              type="text"
              placeholder="🔍 Buscar negocios, servicios o profesionales..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="search-input"
            />
          </div>
          
          <div className="type-filter">
            <select
              value={selectedType}
              onChange={(e) => setSelectedType(e.target.value)}
              className="type-select"
            >
              <option value="">🏷️ Todos los tipos</option>
              {businessTypes.map(type => (
                <option key={type} value={type}>{type}</option>
              ))}
            </select>
          </div>
        </div>

        {error && (
          <div className="error-message">
            ❌ {error}
            <button onClick={loadBusinesses} className="retry-btn">
              🔄 Reintentar
            </button>
          </div>
        )}

        {/* Estadísticas */}
        <div className="stats-section">
          <div className="stat-card">
            <span className="stat-number">{filteredBusinesses.length}</span>
            <span className="stat-label">Negocios encontrados</span>
          </div>
          <div className="stat-card">
            <span className="stat-number">{new Set(filteredBusinesses.filter(b => b.businessType).map(b => b.businessType)).size}</span>
            <span className="stat-label">Categorías disponibles</span>
          </div>
        </div>

        {/* Lista de negocios */}
        {filteredBusinesses.length === 0 ? (
          <div className="no-results">
            <h3>🔍 No se encontraron negocios</h3>
            <p>Prueba ajustando tus filtros de búsqueda</p>
            <button onClick={() => { setSearchTerm(''); setSelectedType(''); }} className="clear-filters-btn">
              🗑️ Limpiar filtros
            </button>
          </div>
        ) : (
          <div className="businesses-grid">
            {filteredBusinesses.map(business => (
              <div 
                key={business.id} 
                className="business-card"
                style={{
                  '--primary-color': business.primaryColor || '#667eea',
                  '--secondary-color': business.secondaryColor || '#764ba2'
                } as React.CSSProperties}
              >
                <div className="business-header">
                  {business.logo ? (
                    <img src={business.logo} alt={business.businessName || 'Negocio'} className="business-logo" />
                  ) : (
                    <div className="business-logo-placeholder">
                      {(business.businessName || 'N').charAt(0).toUpperCase()}
                    </div>
                  )}
                  <div className="business-info">
                    <h3 className="business-name">{business.businessName || 'Sin nombre'}</h3>
                    <span className="business-type">
                      {business.businessType || 'Sin categoría'}
                    </span>
                    <p className="business-admin">👤 {business.admin?.name || 'Sin administrador'}</p>
                  </div>
                </div>

                <div className="business-content">
                  <p className="business-description">{business.description || 'Sin descripción disponible'}</p>
                  
                  <div className="business-details">
                    {business.address && (
                      <div className="detail-item">
                        <span className="detail-icon">📍</span>
                        <span className="detail-text">{business.address}</span>
                      </div>
                    )}
                    
                    {business.phone && (
                      <div className="detail-item">
                        <span className="detail-icon">📞</span>
                        <span className="detail-text">{business.phone}</span>
                      </div>
                    )}
                    
                    <div className="detail-item">
                      <span className="detail-icon">🕒</span>
                      <span className="detail-text">
                        {getWorkingDaysText(business.workingDays)} | {formatTime(business.startTime || '09:00')} - {formatTime(business.endTime || '18:00')}
                      </span>
                    </div>
                  </div>
                </div>

                <div className="business-actions">
                  <Link 
                    to={`/business/${business.adminId}`}
                    className="btn btn-outline"
                  >
                    📋 Ver Perfil
                  </Link>
                  <Link 
                    to={`/booking/${business.adminId}`}
                    className="btn btn-primary"
                  >
                    📅 Agendar Cita
                  </Link>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
};

export default BusinessListPage;
