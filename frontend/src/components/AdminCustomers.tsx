import React, { useState, useEffect } from 'react';
import { CustomerProfile, getCustomersByBusiness, getTopCustomers, getCustomerSegmentStats, CustomerStats } from '../services/adminService';
import './AdminCustomers.css';

interface AdminCustomersProps {
  businessId: string;
}

const AdminCustomers: React.FC<AdminCustomersProps> = ({ businessId }) => {
  const [customers, setCustomers] = useState<CustomerProfile[]>([]);
  const [topCustomers, setTopCustomers] = useState<CustomerProfile[]>([]);
  const [stats, setStats] = useState<CustomerStats | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [activeTab, setActiveTab] = useState('all');
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedSegment, setSelectedSegment] = useState('all');

  useEffect(() => {
    if (businessId) {
      loadCustomersData();
    }
  }, [businessId]);

  const loadCustomersData = async () => {
    try {
      setLoading(true);
      setError('');

      const [customersData, topCustomersData, statsData] = await Promise.all([
        getCustomersByBusiness(businessId),
        getTopCustomers(businessId, 10),
        getCustomerSegmentStats(businessId)
      ]);

      setCustomers(customersData);
      setTopCustomers(topCustomersData);
      setStats(statsData);
    } catch (err) {
      setError('Error cargando datos de clientes');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const filteredCustomers = customers.filter(customer => {
    const matchesSearch = customer.firstName.toLowerCase().includes(searchTerm.toLowerCase()) ||
                         customer.lastName.toLowerCase().includes(searchTerm.toLowerCase()) ||
                         customer.email.toLowerCase().includes(searchTerm.toLowerCase());
    
    const matchesSegment = selectedSegment === 'all' || customer.customerSegment === selectedSegment;
    
    return matchesSearch && matchesSegment;
  });

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'active': return '#28a745';
      case 'inactive': return '#dc3545';
      case 'pending': return '#ffc107';
      default: return '#6c757d';
    }
  };

  const getSegmentColor = (segment: string) => {
    switch (segment.toLowerCase()) {
      case 'vip': return '#6f42c1';
      case 'regular': return '#0066cc';
      case 'new': return '#28a745';
      default: return '#6c757d';
    }
  };

  const formatCurrency = (amount: number) => {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'EUR'
    }).format(amount);
  };

  const formatDate = (dateString: string) => {
    if (!dateString) return '-';
    return new Date(dateString).toLocaleDateString('es-ES');
  };

  if (loading) {
    return <div className="loading">Cargando datos de clientes...</div>;
  }

  if (error) {
    return <div className="error-message">{error}</div>;
  }

  return (
    <div className="admin-customers">
      <div className="customers-header">
        <h2>Gestión de Clientes</h2>
        <button className="btn btn-primary">
          + Agregar Cliente
        </button>
      </div>

      {/* Customer Stats */}
      {stats && (
        <div className="customer-stats">
          <div className="stat-card">
            <div className="stat-icon">👥</div>
            <div className="stat-info">
              <h3>{stats.totalCustomers}</h3>
              <p>Total Clientes</p>
            </div>
          </div>
          <div className="stat-card">
            <div className="stat-icon">✨</div>
            <div className="stat-info">
              <h3>{stats.newCustomersThisMonth}</h3>
              <p>Nuevos este mes</p>
            </div>
          </div>
          <div className="stat-card">
            <div className="stat-icon">👑</div>
            <div className="stat-info">
              <h3>{stats.segments.VIP || 0}</h3>
              <p>Clientes VIP</p>
            </div>
          </div>
          <div className="stat-card">
            <div className="stat-icon">🔄</div>
            <div className="stat-info">
              <h3>{stats.segments.Regular || 0}</h3>
              <p>Clientes Regulares</p>
            </div>
          </div>
        </div>
      )}

      {/* Tabs */}
      <div className="tabs-container">
        <button
          className={`tab-button ${activeTab === 'all' ? 'active' : ''}`}
          onClick={() => setActiveTab('all')}
        >
          Todos los Clientes ({customers.length})
        </button>
        <button
          className={`tab-button ${activeTab === 'top' ? 'active' : ''}`}
          onClick={() => setActiveTab('top')}
        >
          Top Clientes ({topCustomers.length})
        </button>
      </div>

      {/* Filters */}
      <div className="filters-container">
        <div className="search-filter">
          <input
            type="text"
            placeholder="Buscar clientes..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="search-input"
          />
        </div>
        <div className="segment-filter">
          <select
            value={selectedSegment}
            onChange={(e) => setSelectedSegment(e.target.value)}
            className="segment-select"
          >
            <option value="all">Todos los segmentos</option>
            <option value="VIP">VIP</option>
            <option value="Regular">Regular</option>
            <option value="New">Nuevo</option>
          </select>
        </div>
      </div>

      {/* Customer List */}
      <div className="customers-content">
        {activeTab === 'all' && (
          <div className="customers-grid">
            {filteredCustomers.length === 0 ? (
              <div className="no-customers">
                <p>No se encontraron clientes con los filtros aplicados.</p>
              </div>
            ) : (
              filteredCustomers.map(customer => (
                <div key={customer.id} className="customer-card">
                  <div className="customer-header">
                    <div className="customer-name">
                      <h3>{customer.firstName} {customer.lastName}</h3>
                      <p className="customer-email">{customer.email}</p>
                    </div>
                    <div className="customer-badges">
                      <span 
                        className="status-badge"
                        style={{ backgroundColor: getStatusColor(customer.status) }}
                      >
                        {customer.status}
                      </span>
                      <span 
                        className="segment-badge"
                        style={{ backgroundColor: getSegmentColor(customer.customerSegment) }}
                      >
                        {customer.customerSegment}
                      </span>
                    </div>
                  </div>

                  <div className="customer-details">
                    <div className="detail-row">
                      <span className="detail-label">Teléfono:</span>
                      <span>{customer.phone || '-'}</span>
                    </div>
                    <div className="detail-row">
                      <span className="detail-label">Total gastado:</span>
                      <span className="amount">{formatCurrency(customer.totalSpent)}</span>
                    </div>
                    <div className="detail-row">
                      <span className="detail-label">Citas totales:</span>
                      <span>{customer.totalAppointments}</span>
                    </div>
                    <div className="detail-row">
                      <span className="detail-label">Completadas:</span>
                      <span className="completed">{customer.completedAppointments}</span>
                    </div>
                    <div className="detail-row">
                      <span className="detail-label">Última cita:</span>
                      <span>{formatDate(customer.lastAppointmentDate)}</span>
                    </div>
                  </div>

                  {customer.notes && (
                    <div className="customer-notes">
                      <p><strong>Notas:</strong> {customer.notes}</p>
                    </div>
                  )}

                  <div className="customer-actions">
                    <button className="btn btn-sm btn-secondary">Ver Detalles</button>
                    <button className="btn btn-sm btn-primary">Nueva Cita</button>
                  </div>
                </div>
              ))
            )}
          </div>
        )}

        {activeTab === 'top' && (
          <div className="top-customers-list">
            <h3>Mejores Clientes por Ingresos</h3>
            <div className="top-customers-table">
              <div className="table-header">
                <div className="col">Ranking</div>
                <div className="col">Cliente</div>
                <div className="col">Total Gastado</div>
                <div className="col">Citas</div>
                <div className="col">Segmento</div>
                <div className="col">Acciones</div>
              </div>
              {topCustomers.map((customer, index) => (
                <div key={customer.id} className="table-row">
                  <div className="col ranking">
                    <span className={`rank-badge rank-${index + 1}`}>
                      {index + 1}
                    </span>
                  </div>
                  <div className="col customer-info">
                    <div>
                      <div className="name">{customer.firstName} {customer.lastName}</div>
                      <div className="email">{customer.email}</div>
                    </div>
                  </div>
                  <div className="col amount">
                    {formatCurrency(customer.totalSpent)}
                  </div>
                  <div className="col appointments">
                    {customer.totalAppointments}
                  </div>
                  <div className="col segment">
                    <span 
                      className="segment-badge"
                      style={{ backgroundColor: getSegmentColor(customer.customerSegment) }}
                    >
                      {customer.customerSegment}
                    </span>
                  </div>
                  <div className="col actions">
                    <button className="btn btn-sm btn-primary">Ver Perfil</button>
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

export default AdminCustomers;
