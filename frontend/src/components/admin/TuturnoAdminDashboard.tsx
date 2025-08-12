import React, { useState, useEffect } from 'react';
import { BusinessProfile } from '../../types';
import { businessProfileService } from '../../services/businessProfileService';
import BusinessProfileManager from './BusinessProfileManager';
import BusinessSettingsManager from './BusinessSettingsManager';
import CustomerManager from './CustomerManager';
import PaymentManager from './PaymentManager';
import NotificationManager from './NotificationManager';
import './HereAdminDashboard.css';

interface HereAdminDashboardProps {
    adminId: string;
}

const HereAdminDashboard: React.FC<HereAdminDashboardProps> = ({ adminId }) => {
    const [businessProfile, setBusinessProfile] = useState<BusinessProfile | null>(null);
    const [activeTab, setActiveTab] = useState<'profile' | 'settings' | 'customers' | 'payments' | 'notifications' | 'analytics'>('profile');
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        loadBusinessProfile();
    }, [adminId]);

    const loadBusinessProfile = async () => {
        try {
            setIsLoading(true);
            setError(null);
            const profile = await businessProfileService.getByAdminId(adminId);
            setBusinessProfile(profile);
            // Si tiene perfil, mostrar la pestaña de clientes por defecto
            if (profile) {
                setActiveTab('customers');
            }
        } catch (error: any) {
            if (error.response?.status === 404) {
                // No existe perfil, mantenerse en la pestaña de perfil
                setBusinessProfile(null);
                setActiveTab('profile');
            } else {
                setError('Error al cargar el perfil del negocio');
            }
        } finally {
            setIsLoading(false);
        }
    };

    const handleProfileUpdate = (updatedProfile: BusinessProfile) => {
        setBusinessProfile(updatedProfile);
    };

    const renderTabContent = () => {
        if (isLoading) {
            return (
                <div className="loading-container">
                    <div className="spinner"></div>
                    <p>Cargando...</p>
                </div>
            );
        }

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
                        <h3>� Analíticas y Reportes</h3>
                        <p>Estadísticas de reservas, ingresos y rendimiento del negocio.</p>
                        <p className="coming-soon-text">Próximamente disponible</p>
                    </div>
                );
            
            default:
                return null;
        }
    };

    return (
        <div className="here-admin-dashboard">
            <div className="dashboard-header">
                <div className="header-content">
                    <h1>Here Admin</h1>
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
                        <span className="tab-icon">�</span>
                        <span className="tab-label">Analíticas</span>
                        <span className="tab-badge coming-soon">Próximamente</span>
                    </button>
                </nav>
            </div>

            <div className="dashboard-content">
                {renderTabContent()}
            </div>

            {/* Quick Stats Bar */}
            {businessProfile && (
                <div className="quick-stats-bar">
                    <div className="quick-stat">
                        <span className="stat-label">Zona Horaria</span>
                        <span className="stat-value">{businessProfile.timezone}</span>
                    </div>
                    <div className="quick-stat">
                        <span className="stat-label">Moneda</span>
                        <span className="stat-value">{businessProfile.currency}</span>
                    </div>
                    <div className="quick-stat">
                        <span className="stat-label">Pagos Anticipados</span>
                        <span className="stat-value">
                            {businessProfile.acceptsAdvancePayments ? 
                                `${businessProfile.advancePaymentPercentage}%` : 
                                'Deshabilitado'
                            }
                        </span>
                    </div>
                    <div className="quick-stat">
                        <span className="stat-label">Notificaciones</span>
                        <span className="stat-value">
                            {businessProfile.sendEmailReminders || businessProfile.sendWhatsAppReminders ? 
                                'Activas' : 
                                'Inactivas'
                            }
                        </span>
                    </div>
                </div>
            )}
        </div>
    );
};

export default HereAdminDashboard;
