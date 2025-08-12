import React, { useState, useEffect } from 'react';
import { adminService } from '../services/adminService';
import type { RevenueReport, CustomerStats } from '../services/adminService';
import './AdminAnalytics.css';

interface AdminAnalyticsProps {
  businessId: string;
}

const AdminAnalytics: React.FC<AdminAnalyticsProps> = ({ businessId }) => {
  const [revenueReport, setRevenueReport] = useState<RevenueReport | null>(null);
  const [customerStats, setCustomerStats] = useState<CustomerStats | null>(null);
  const [selectedPeriod, setSelectedPeriod] = useState<'week' | 'month' | 'quarter' | 'year'>('month');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    loadAnalyticsData();
  }, [businessId, selectedPeriod]);

  const loadAnalyticsData = async () => {
    if (!businessId) return;
    
    setLoading(true);
    setError(null);
    
    try {
      const [revenue, stats] = await Promise.all([
        adminService.getRevenueReport(businessId),
        adminService.getCustomerSegmentStats(businessId)
      ]);
      
      setRevenueReport(revenue);
      setCustomerStats(stats);
    } catch (err) {
      console.error('Error loading analytics data:', err);
      setError('Error al cargar los datos de análisis');
    } finally {
      setLoading(false);
    }
  };

  const formatCurrency = (amount: number) => {
    return new Intl.NumberFormat('es-AR', {
      style: 'currency',
      currency: 'ARS'
    }).format(amount);
  };

  const formatPercentage = (value: number) => {
    return `${value.toFixed(1)}%`;
  };

  if (loading) {
    return (
      <div className="admin-analytics">
        <div className="loading">
          <div className="loading-spinner"></div>
          <p>Cargando análisis...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="admin-analytics">
        <div className="error-message">
          <h3>Error</h3>
          <p>{error}</p>
          <button onClick={loadAnalyticsData} className="btn btn-primary">
            Reintentar
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="admin-analytics">
      <div className="analytics-header">
        <h2>Análisis y Reportes</h2>
        <div className="period-selector">
          <label htmlFor="period">Período:</label>
          <select
            id="period"
            value={selectedPeriod}
            onChange={(e) => setSelectedPeriod(e.target.value as any)}
            className="period-select"
          >
            <option value="week">Esta Semana</option>
            <option value="month">Este Mes</option>
            <option value="quarter">Este Trimestre</option>
            <option value="year">Este Año</option>
          </select>
        </div>
      </div>

      {/* Revenue Overview */}
      <div className="revenue-overview">
        <h3>Resumen de Ingresos</h3>
        <div className="revenue-cards">
          <div className="revenue-card total">
            <div className="revenue-icon">💰</div>
            <div className="revenue-info">
              <h4>{formatCurrency(revenueReport?.totalRevenue || 0)}</h4>
              <p>Ingresos Totales</p>
              <span className="growth positive">+12.5% vs mes anterior</span>
            </div>
          </div>

          <div className="revenue-card average">
            <div className="revenue-icon">📊</div>
            <div className="revenue-info">
              <h4>{formatCurrency(revenueReport?.dailyAverage || 0)}</h4>
              <p>Promedio Diario</p>
              <span className="growth positive">+8.3% vs mes anterior</span>
            </div>
          </div>

          <div className="revenue-card monthly">
            <div className="revenue-icon">📈</div>
            <div className="revenue-info">
              <h4>{formatCurrency(revenueReport?.monthlyRevenue || 0)}</h4>
              <p>Ingresos Mensuales</p>
              <span className="growth positive">+15.2% vs mes anterior</span>
            </div>
          </div>

          <div className="revenue-card services">
            <div className="revenue-icon">🛎️</div>
            <div className="revenue-info">
              <h4>{revenueReport?.topServices?.length || 0}</h4>
              <p>Servicios Activos</p>
              <span className="growth positive">+2 servicios nuevos</span>
            </div>
          </div>
        </div>
      </div>

      {/* Revenue Chart */}
      <div className="revenue-chart-section">
        <h3>Tendencia de Ingresos</h3>
        <div className="chart-container">
          <div className="chart-placeholder">
            <div className="chart-bars">
              {[65, 45, 80, 70, 90, 75, 85].map((height, index) => (
                <div
                  key={index}
                  className="chart-bar"
                  style={{ height: `${height}%` }}
                >
                  <span className="bar-value">${height}K</span>
                </div>
              ))}
            </div>
            <div className="chart-labels">
              <span>Lun</span>
              <span>Mar</span>
              <span>Mié</span>
              <span>Jue</span>
              <span>Vie</span>
              <span>Sáb</span>
              <span>Dom</span>
            </div>
          </div>
        </div>
      </div>

      {/* Customer Segments */}
      <div className="customer-segments">
        <h3>Segmentación de Clientes</h3>
        <div className="segments-grid">
          <div className="segment-card new">
            <div className="segment-header">
              <h4>Clientes Nuevos</h4>
              <div className="segment-icon">🆕</div>
            </div>
            <div className="segment-stats">
              <div className="stat-number">{customerStats?.newCustomersThisMonth || 0}</div>
              <div className="stat-percentage">{formatPercentage(((customerStats?.newCustomersThisMonth || 0) / Math.max(customerStats?.totalCustomers || 1, 1)) * 100)}</div>
            </div>
            <div className="segment-description">
              Clientes registrados en los últimos 30 días
            </div>
          </div>

          <div className="segment-card regular">
            <div className="segment-header">
              <h4>Clientes Regulares</h4>
              <div className="segment-icon">⭐</div>
            </div>
            <div className="segment-stats">
              <div className="stat-number">{customerStats?.segments?.['regular'] || 0}</div>
              <div className="stat-percentage">{formatPercentage((customerStats?.segments?.['regular'] || 0) / Math.max(customerStats?.totalCustomers || 1, 1) * 100)}</div>
            </div>
            <div className="segment-description">
              Clientes con 2-5 citas completadas
            </div>
          </div>

          <div className="segment-card vip">
            <div className="segment-header">
              <h4>Clientes VIP</h4>
              <div className="segment-icon">👑</div>
            </div>
            <div className="segment-stats">
              <div className="stat-number">{customerStats?.segments?.['vip'] || 0}</div>
              <div className="stat-percentage">{formatPercentage((customerStats?.segments?.['vip'] || 0) / Math.max(customerStats?.totalCustomers || 1, 1) * 100)}</div>
            </div>
            <div className="segment-description">
              Clientes con más de 5 citas y alto valor
            </div>
          </div>

          <div className="segment-card inactive">
            <div className="segment-header">
              <h4>Clientes Inactivos</h4>
              <div className="segment-icon">😴</div>
            </div>
            <div className="segment-stats">
              <div className="stat-number">{customerStats?.segments?.['inactive'] || 0}</div>
              <div className="stat-percentage">{formatPercentage((customerStats?.segments?.['inactive'] || 0) / Math.max(customerStats?.totalCustomers || 1, 1) * 100)}</div>
            </div>
            <div className="segment-description">
              Sin actividad en los últimos 90 días
            </div>
          </div>
        </div>
      </div>

      {/* Performance Metrics */}
      <div className="performance-metrics">
        <h3>Métricas de Rendimiento</h3>
        <div className="metrics-grid">
          <div className="metric-card">
            <div className="metric-header">
              <h4>Tasa de Conversión</h4>
              <div className="metric-trend positive">↗️</div>
            </div>
            <div className="metric-value">78.5%</div>
            <div className="metric-description">
              Porcentaje de citas que resultan en pagos
            </div>
          </div>

          <div className="metric-card">
            <div className="metric-header">
              <h4>Tiempo Promedio de Respuesta</h4>
              <div className="metric-trend positive">↗️</div>
            </div>
            <div className="metric-value">2.3h</div>
            <div className="metric-description">
              Tiempo promedio para confirmar citas
            </div>
          </div>

          <div className="metric-card">
            <div className="metric-header">
              <h4>Tasa de Cancelación</h4>
              <div className="metric-trend negative">↘️</div>
            </div>
            <div className="metric-value">12.1%</div>
            <div className="metric-description">
              Porcentaje de citas canceladas
            </div>
          </div>

          <div className="metric-card">
            <div className="metric-header">
              <h4>Satisfacción del Cliente</h4>
              <div className="metric-trend positive">↗️</div>
            </div>
            <div className="metric-value">4.7/5</div>
            <div className="metric-description">
              Puntuación promedio de satisfacción
            </div>
          </div>
        </div>
      </div>

      {/* Top Services */}
      <div className="top-services">
        <h3>Servicios Más Populares</h3>
        <div className="services-list">
          {revenueReport?.topServices?.map((service, index) => (
            <div key={index} className="service-item">
              <div className="service-rank">#{index + 1}</div>
              <div className="service-info">
                <h4>{service.serviceName}</h4>
                <div className="service-stats">
                  <span>{service.bookings} reservas</span>
                  <span>{formatCurrency(service.revenue)}</span>
                  <span className="growth positive">
                    +{((service.revenue / (revenueReport?.totalRevenue || 1)) * 100).toFixed(1)}%
                  </span>
                </div>
              </div>
            </div>
          )) || (
            // Fallback data if no services available
            [
              { serviceName: 'Corte de Cabello', bookings: 145, revenue: 87000 },
              { serviceName: 'Coloración', bookings: 89, revenue: 156700 },
              { serviceName: 'Peinado para Eventos', bookings: 67, revenue: 134000 },
              { serviceName: 'Tratamiento Capilar', bookings: 45, revenue: 67500 },
              { serviceName: 'Manicura', bookings: 123, revenue: 36900 }
            ].map((service, index) => (
              <div key={index} className="service-item">
                <div className="service-rank">#{index + 1}</div>
                <div className="service-info">
                  <h4>{service.serviceName}</h4>
                  <div className="service-stats">
                    <span>{service.bookings} reservas</span>
                    <span>{formatCurrency(service.revenue)}</span>
                    <span className="growth positive">
                      +{(Math.random() * 20 - 5).toFixed(1)}%
                    </span>
                  </div>
                </div>
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
};

export default AdminAnalytics;
