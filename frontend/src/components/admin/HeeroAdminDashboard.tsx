import React, { useState, useEffect } from 'react';
import { BusinessProfile } from '../../types';
import { businessProfileService } from '../../services/businessProfileService';
import BusinessProfileManager from './BusinessProfileManager';
import BusinessSettingsManager from './BusinessSettingsManager';
import CustomerManager from './CustomerManager';
import PaymentManager from './PaymentManager';
import NotificationManager from './NotificationManager';
import './HeeroAdminDashboard.css';

interface HeeroAdminDashboardProps {
    adminId: string;
}

const HeeroAdminDashboard: React.FC<HeeroAdminDashboardProps> = ({ adminId }) => {
    const [businessProfile, setBusinessProfile] = useState<BusinessProfile | null>(null);
    const [activeTab, setActiveTab] = useState<'profile' | 'settings' | 'customers' | 'payments' | 'notifications' | 'analytics'>('profile');
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        loadBusinessProfile();
    }, [adminId]);

    const loadBusinessProfile = async () => {
        setIsLoading(true);
        setError(null);
        
        try {
            // Intentar obtener el perfil de negocio existente
            const profile = await businessProfileService.getByAdminId(adminId);
            setBusinessProfile(profile);
        } catch (err) {
            console.error('Error loading business profile:', err);
            // Si no existe perfil, no es un error crítico
            setBusinessProfile(null);
        } finally {
            setIsLoading(false);
        }
    };

    const handleProfileUpdate = (updatedProfile: BusinessProfile) => {
        setBusinessProfile(updatedProfile);
    };

    const renderTabContent = () => {
        switch (activeTab) {
            case 'profile':
                return (
                    <BusinessProfileManager 
                        adminId={adminId}
                    />
                );
            
            case 'settings':
                if (!businessProfile) {
                    return (
                        <div className="no-profile-message">
                            <h3>Necesitas crear un perfil de negocio primero</h3>
                            <p>Ve a la pestaña "Perfil" para configurar tu negocio.</p>
                        </div>
                    );
                }
                return (
                    <BusinessSettingsManager 
                        businessProfile={businessProfile}
                        onProfileUpdate={handleProfileUpdate}
                    />
                );
            
            case 'customers':
                if (!businessProfile) {
                    return (
                        <div className="no-profile-message">
                            <h3>Necesitas crear un perfil de negocio primero</h3>
                            <p>Ve a la pestaña "Perfil" para configurar tu negocio.</p>
                        </div>
                    );
                }
                return (
                    <CustomerManager 
                        businessProfile={businessProfile}
                    />
                );
            
            case 'payments':
                if (!businessProfile) {
                    return (
                        <div className="no-profile-message">
                            <h3>Necesitas crear un perfil de negocio primero</h3>
                            <p>Ve a la pestaña "Perfil" para configurar tu negocio.</p>
                        </div>
                    );
                }
                return (
                    <PaymentManager 
                        businessProfile={businessProfile}
                    />
                );
            
            case 'notifications':
                if (!businessProfile) {
                    return (
                        <div className="no-profile-message">
                            <h3>Necesitas crear un perfil de negocio primero</h3>
                            <p>Ve a la pestaña "Perfil" para configurar tu negocio.</p>
                        </div>
                    );
                }
                return (
                    <NotificationManager 
                        businessProfile={businessProfile}
                    />
                );
            
            case 'analytics':
                return (
                    <div className="coming-soon">
                        <h3>📊 Analíticas y Reportes</h3>
                        <p>Estadísticas de reservas, ingresos y rendimiento del negocio.</p>
                        <p className="coming-soon-text">Próximamente disponible</p>
                    </div>
                );
            
            default:
                return null;
        }
    };

    return (
        <div className="heero-admin-dashboard">
            <div className="dashboard-header">
                <div className="header-content">
                    <h1>Heero Admin</h1>
                    {businessProfile && (
                        <div className="business-info">
                            <span className="business-name">{businessProfile.businessName}</span>
                            <span className="business-status">
                                <span className="status-indicator active"></span>
                                Activo
                            </span>
                        </div>
                    )}
                </div>
            </div>

            {error && (
                <div className="alert alert-error">
                    {error}
                </div>
            )}

            <div className="dashboard-nav">
                <nav className="nav-tabs">
                    <button 
                        className={`nav-tab ${activeTab === 'profile' ? 'active' : ''}`}
                        onClick={() => setActiveTab('profile')}
                    >
                        <span className="tab-icon">🏢</span>
                        <span className="tab-label">Perfil del Negocio</span>
                        {!businessProfile && <span className="tab-badge">!</span>}
                    </button>
                    
                    <button 
                        className={`nav-tab ${activeTab === 'settings' ? 'active' : ''} ${!businessProfile ? 'disabled' : ''}`}
                        onClick={() => businessProfile && setActiveTab('settings')}
                        disabled={!businessProfile}
                    >
                        <span className="tab-icon">⚙️</span>
                        <span className="tab-label">Configuración</span>
                    </button>
                    
                    <button 
                        className={`nav-tab ${activeTab === 'customers' ? 'active' : ''} ${!businessProfile ? 'disabled' : ''}`}
                        onClick={() => businessProfile && setActiveTab('customers')}
                        disabled={!businessProfile}
                    >
                        <span className="tab-icon">👥</span>
                        <span className="tab-label">Clientes</span>
                    </button>
                    
                    <button 
                        className={`nav-tab ${activeTab === 'payments' ? 'active' : ''} ${!businessProfile ? 'disabled' : ''}`}
                        onClick={() => businessProfile && setActiveTab('payments')}
                        disabled={!businessProfile}
                    >
                        <span className="tab-icon">💳</span>
                        <span className="tab-label">Pagos</span>
                    </button>
                    
                    <button 
                        className={`nav-tab ${activeTab === 'notifications' ? 'active' : ''} ${!businessProfile ? 'disabled' : ''}`}
                        onClick={() => businessProfile && setActiveTab('notifications')}
                        disabled={!businessProfile}
                    >
                        <span className="tab-icon">📧</span>
                        <span className="tab-label">Notificaciones</span>
                    </button>
                    
                    <button 
                        className={`nav-tab ${activeTab === 'analytics' ? 'active' : ''} ${!businessProfile ? 'disabled' : ''}`}
                        onClick={() => businessProfile && setActiveTab('analytics')}
                        disabled={!businessProfile}
                    >
                        <span className="tab-icon">📊</span>
                        <span className="tab-label">Analíticas</span>
                        <span className="tab-badge coming-soon">Próximamente</span>
                    </button>
                </nav>
            </div>

            <div className="dashboard-content">
                {renderTabContent()}
            </div>

            {businessProfile && (
                <div className="quick-stats-bar">
                    <div className="quick-stat">
                        <div className="stat-label">Estado del Negocio</div>
                        <div className="stat-value">Activo</div>
                    </div>
                    <div className="quick-stat">
                        <div className="stat-label">Última Actualización</div>
                        <div className="stat-value">
                            {businessProfile.updatedAt ? 
                                new Date(businessProfile.updatedAt).toLocaleDateString() : 
                                'N/A'
                            }
                        </div>
                    </div>
                    <div className="quick-stat">
                        <div className="stat-label">Configuración</div>
                        <div className="stat-value">
                            {businessProfile.acceptsAdvancePayments ? 'Completa' : 'Básica'}
                        </div>
                    </div>
                    <div className="quick-stat">
                        <div className="stat-label">Notificaciones</div>
                        <div className="stat-value">
                            {businessProfile.sendEmailReminders ? 'Activadas' : 'Inactivas'}
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default HeeroAdminDashboard;
