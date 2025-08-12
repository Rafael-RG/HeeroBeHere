import React, { useState, useEffect } from 'react';
import { adminService } from '../services/adminService';
import type { BusinessProfile } from '../services/adminService';
import './AdminProfile.css';

interface AdminProfileProps {
  userId: string;
}

const AdminProfile: React.FC<AdminProfileProps> = ({ userId }) => {
  const [businesses, setBusinesses] = useState<BusinessProfile[]>([]);
  const [selectedBusiness, setSelectedBusiness] = useState<BusinessProfile | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    loadBusinessProfiles();
  }, [userId]);

  const loadBusinessProfiles = async () => {
    try {
      setLoading(true);
      console.log('Loading business profiles for userId:', userId);
      const businessData = await adminService.getAllBusinessProfiles();
      console.log('All business profiles:', businessData);
      
      // Filter businesses where the current user is the admin
      const userBusinesses = businessData.filter((business: any) => {
        console.log(`Comparing business AdminId ${business.AdminId} with userId ${userId}`);
        return business.AdminId === userId;
      });
      
      console.log('Filtered user businesses:', userBusinesses);
      setBusinesses(userBusinesses);
      if (userBusinesses.length > 0) {
        setSelectedBusiness(userBusinesses[0]);
      }
    } catch (err) {
      setError('Error al cargar los perfiles de negocio');
      console.error('Error loading business profiles:', err);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return <div className="loading">Cargando perfil...</div>;
  }

  if (error) {
    return <div className="error-message">{error}</div>;
  }

  if (businesses.length === 0) {
    return (
      <div className="no-businesses">
        <h3>No hay negocios configurados</h3>
        <p>Configura tu primer negocio para comenzar a usar el panel administrativo.</p>
      </div>
    );
  }

  return (
    <div className="admin-profile">
      <div className="profile-header">
        <h2>Mi Perfil</h2>
        {businesses.length > 1 && (
          <div className="business-selector">
            <label htmlFor="business-select">Seleccionar negocio:</label>
            <select
              id="business-select"
              value={selectedBusiness?.id || ''}
              onChange={(e) => {
                const business = businesses.find(b => b.id === e.target.value);
                setSelectedBusiness(business || null);
              }}
            >
              {businesses.map(business => (
                <option key={business.id} value={business.id}>
                  {business.businessName}
                </option>
              ))}
            </select>
          </div>
        )}
      </div>

      {selectedBusiness && (
        <div className="profile-content">
          {/* Admin Info */}
          <div className="admin-info-card">
            <div className="admin-avatar">
              <img src={selectedBusiness.admin.avatar} alt={selectedBusiness.admin.fullName} />
            </div>
            <div className="admin-details">
              <h3>{selectedBusiness.admin.fullName}</h3>
              <p className="admin-email">{selectedBusiness.admin.email}</p>
              <p className="admin-phone">{selectedBusiness.admin.phone}</p>
            </div>
          </div>

          {/* Business Info */}
          <div className="business-info-card">
            <div className="business-header">
              <div className="business-logo">
                <img src={selectedBusiness.logo} alt={selectedBusiness.businessName} />
              </div>
              <div className="business-basic-info">
                <h3>{selectedBusiness.businessName}</h3>
                <span className="business-type">{selectedBusiness.businessType}</span>
              </div>
            </div>

            <div className="business-details">
              <div className="detail-section">
                <h4>Información de Contacto</h4>
                <div className="detail-item">
                  <strong>Email:</strong> {selectedBusiness.email}
                </div>
                <div className="detail-item">
                  <strong>Teléfono:</strong> {selectedBusiness.phone}
                </div>
                <div className="detail-item">
                  <strong>Dirección:</strong> {selectedBusiness.address}
                </div>
                {selectedBusiness.website && (
                  <div className="detail-item">
                    <strong>Sitio Web:</strong> 
                    <a href={selectedBusiness.website} target="_blank" rel="noopener noreferrer">
                      {selectedBusiness.website}
                    </a>
                  </div>
                )}
              </div>

              <div className="detail-section">
                <h4>Descripción</h4>
                <p>{selectedBusiness.description}</p>
              </div>

              <div className="detail-section">
                <h4>Horarios de Trabajo</h4>
                <div className="working-hours">
                  <div className="detail-item">
                    <strong>Días:</strong> {selectedBusiness.workingDays.join(', ')}
                  </div>
                  <div className="detail-item">
                    <strong>Horario:</strong> {selectedBusiness.startTime} - {selectedBusiness.endTime}
                  </div>
                  <div className="detail-item">
                    <strong>Duración de citas:</strong> {selectedBusiness.slotDurationMinutes} minutos
                  </div>
                </div>
              </div>

              <div className="detail-section">
                <h4>Configuración de Pagos</h4>
                <div className="payment-settings">
                  <div className="setting-item">
                    <span className={`setting-status ${selectedBusiness.allowOnlinePayments ? 'enabled' : 'disabled'}`}>
                      {selectedBusiness.allowOnlinePayments ? '✓' : '✗'}
                    </span>
                    <span>Pagos en línea {selectedBusiness.allowOnlinePayments ? 'habilitados' : 'deshabilitados'}</span>
                  </div>
                  <div className="setting-item">
                    <span className={`setting-status ${selectedBusiness.requireAdvancePayment ? 'enabled' : 'disabled'}`}>
                      {selectedBusiness.requireAdvancePayment ? '✓' : '✗'}
                    </span>
                    <span>Pago anticipado {selectedBusiness.requireAdvancePayment ? 'requerido' : 'opcional'}</span>
                  </div>
                </div>
              </div>

              <div className="detail-section">
                <h4>Colores de Marca</h4>
                <div className="brand-colors">
                  <div className="color-item">
                    <div 
                      className="color-swatch" 
                      style={{ backgroundColor: selectedBusiness.primaryColor }}
                    ></div>
                    <span>Primario: {selectedBusiness.primaryColor}</span>
                  </div>
                  <div className="color-item">
                    <div 
                      className="color-swatch" 
                      style={{ backgroundColor: selectedBusiness.secondaryColor }}
                    ></div>
                    <span>Secundario: {selectedBusiness.secondaryColor}</span>
                  </div>
                </div>
              </div>
            </div>

            <div className="business-actions">
              <button className="btn btn-primary">Editar Información</button>
              <button className="btn btn-secondary">Configurar Horarios</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default AdminProfile;
