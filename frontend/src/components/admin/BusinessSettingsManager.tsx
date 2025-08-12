import React, { useState, useEffect } from 'react';
import { 
    BusinessProfile,
    NotificationSettingsRequest,
    PaymentSettingsRequest,
    WorkingHoursRequest
} from '../../types';
import { businessProfileService } from '../../services/businessProfileService';
import './BusinessSettingsManager.css';

interface BusinessSettingsManagerProps {
    businessProfile: BusinessProfile;
    onProfileUpdate: (profile: BusinessProfile) => void;
}

const BusinessSettingsManager: React.FC<BusinessSettingsManagerProps> = ({ 
    businessProfile, 
    onProfileUpdate 
}) => {
    const [activeTab, setActiveTab] = useState<'hours' | 'payments' | 'notifications'>('hours');
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [successMessage, setSuccessMessage] = useState<string | null>(null);

    // Working Hours State
    const [workingHours, setWorkingHours] = useState<WorkingHoursRequest>({
        workingDays: ['monday', 'tuesday', 'wednesday', 'thursday', 'friday'],
        workingHours: {
            monday: { start: '09:00', end: '18:00' },
            tuesday: { start: '09:00', end: '18:00' },
            wednesday: { start: '09:00', end: '18:00' },
            thursday: { start: '09:00', end: '18:00' },
            friday: { start: '09:00', end: '18:00' },
            saturday: { start: '09:00', end: '14:00' },
            sunday: { start: '10:00', end: '16:00' }
        }
    });

    // Payment Settings State
    const [paymentSettings, setPaymentSettings] = useState<PaymentSettingsRequest>({
        acceptsAdvancePayments: false,
        advancePaymentPercentage: 50,
        paymentGateways: [],
        mercadoPagoAccessToken: '',
        stripeSecretKey: ''
    });

    // Notification Settings State
    const [notificationSettings, setNotificationSettings] = useState<NotificationSettingsRequest>({
        sendEmailReminders: true,
        sendWhatsAppReminders: false,
        emailReminderHours: 24,
        whatsappReminderHours: 2,
        whatsappBusinessApiToken: ''
    });

    useEffect(() => {
        // Cargar configuraciones existentes
        loadSettings();
    }, [businessProfile]);

    const loadSettings = () => {
        try {
            // Cargar horarios de trabajo
            if (businessProfile.workingDays && businessProfile.workingHours) {
                const workingDaysData = JSON.parse(businessProfile.workingDays);
                const workingHoursData = JSON.parse(businessProfile.workingHours);
                
                setWorkingHours({
                    workingDays: workingDaysData,
                    workingHours: workingHoursData
                });
            }

            // Cargar configuración de pagos
            if (businessProfile.paymentGateways) {
                const gateways = JSON.parse(businessProfile.paymentGateways);
                setPaymentSettings({
                    acceptsAdvancePayments: businessProfile.acceptsAdvancePayments,
                    advancePaymentPercentage: businessProfile.advancePaymentPercentage,
                    paymentGateways: gateways,
                    mercadoPagoAccessToken: businessProfile.mercadoPagoAccessToken || '',
                    stripeSecretKey: businessProfile.stripeSecretKey || ''
                });
            }

            // Cargar configuración de notificaciones
            setNotificationSettings({
                sendEmailReminders: businessProfile.sendEmailReminders,
                sendWhatsAppReminders: businessProfile.sendWhatsAppReminders,
                emailReminderHours: businessProfile.emailReminderHours,
                whatsappReminderHours: businessProfile.whatsappReminderHours,
                whatsappBusinessApiToken: businessProfile.whatsappBusinessApiToken || ''
            });
        } catch (error) {
            console.error('Error loading settings:', error);
        }
    };

    const clearMessages = () => {
        setError(null);
        setSuccessMessage(null);
    };

    const handleWorkingHoursSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setIsLoading(true);
        clearMessages();

        try {
            const updatedProfile = await businessProfileService.updateWorkingHours(
                businessProfile.id,
                workingHours
            );
            onProfileUpdate(updatedProfile);
            setSuccessMessage('Horarios de trabajo actualizados exitosamente');
        } catch (error) {
            setError('Error al actualizar los horarios de trabajo');
        } finally {
            setIsLoading(false);
        }
    };

    const handlePaymentSettingsSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setIsLoading(true);
        clearMessages();

        try {
            const updatedProfile = await businessProfileService.updatePaymentSettings(
                businessProfile.id,
                paymentSettings
            );
            onProfileUpdate(updatedProfile);
            setSuccessMessage('Configuración de pagos actualizada exitosamente');
        } catch (error) {
            setError('Error al actualizar la configuración de pagos');
        } finally {
            setIsLoading(false);
        }
    };

    const handleNotificationSettingsSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setIsLoading(true);
        clearMessages();

        try {
            const updatedProfile = await businessProfileService.updateNotificationSettings(
                businessProfile.id,
                notificationSettings
            );
            onProfileUpdate(updatedProfile);
            setSuccessMessage('Configuración de notificaciones actualizada exitosamente');
        } catch (error) {
            setError('Error al actualizar la configuración de notificaciones');
        } finally {
            setIsLoading(false);
        }
    };

    const handleDayToggle = (day: string) => {
        setWorkingHours(prev => ({
            ...prev,
            workingDays: prev.workingDays.includes(day)
                ? prev.workingDays.filter(d => d !== day)
                : [...prev.workingDays, day]
        }));
    };

    const handleTimeChange = (day: string, type: 'start' | 'end', value: string) => {
        setWorkingHours(prev => ({
            ...prev,
            workingHours: {
                ...prev.workingHours,
                [day]: {
                    ...prev.workingHours[day],
                    [type]: value
                }
            }
        }));
    };

    const handlePaymentGatewayToggle = (gateway: string) => {
        setPaymentSettings(prev => ({
            ...prev,
            paymentGateways: prev.paymentGateways.includes(gateway)
                ? prev.paymentGateways.filter(g => g !== gateway)
                : [...prev.paymentGateways, gateway]
        }));
    };

    const daysOfWeek = [
        { key: 'monday', label: 'Lunes' },
        { key: 'tuesday', label: 'Martes' },
        { key: 'wednesday', label: 'Miércoles' },
        { key: 'thursday', label: 'Jueves' },
        { key: 'friday', label: 'Viernes' },
        { key: 'saturday', label: 'Sábado' },
        { key: 'sunday', label: 'Domingo' }
    ];

    return (
        <div className="business-settings-manager">
            <div className="header">
                <h2>Configuración del Negocio</h2>
                <p>Configura horarios, pagos y notificaciones para tu negocio</p>
            </div>

            {error && (
                <div className="alert alert-error">
                    {error}
                </div>
            )}

            {successMessage && (
                <div className="alert alert-success">
                    {successMessage}
                </div>
            )}

            <div className="tabs">
                <button 
                    className={`tab ${activeTab === 'hours' ? 'active' : ''}`}
                    onClick={() => setActiveTab('hours')}
                >
                    🕒 Horarios
                </button>
                <button 
                    className={`tab ${activeTab === 'payments' ? 'active' : ''}`}
                    onClick={() => setActiveTab('payments')}
                >
                    💳 Pagos
                </button>
                <button 
                    className={`tab ${activeTab === 'notifications' ? 'active' : ''}`}
                    onClick={() => setActiveTab('notifications')}
                >
                    📱 Notificaciones
                </button>
            </div>

            <div className="tab-content">
                {activeTab === 'hours' && (
                    <form onSubmit={handleWorkingHoursSubmit} className="settings-form">
                        <h3>Horarios de Trabajo</h3>
                        
                        <div className="working-days">
                            <h4>Días Laborables</h4>
                            <div className="days-grid">
                                {daysOfWeek.map(day => (
                                    <label key={day.key} className="day-checkbox">
                                        <input
                                            type="checkbox"
                                            checked={workingHours.workingDays.includes(day.key)}
                                            onChange={() => handleDayToggle(day.key)}
                                        />
                                        <span>{day.label}</span>
                                    </label>
                                ))}
                            </div>
                        </div>

                        <div className="working-hours">
                            <h4>Horarios por Día</h4>
                            <div className="hours-grid">
                                {daysOfWeek.map(day => (
                                    <div key={day.key} className={`hour-row ${!workingHours.workingDays.includes(day.key) ? 'disabled' : ''}`}>
                                        <span className="day-label">{day.label}</span>
                                        <input
                                            type="time"
                                            value={workingHours.workingHours[day.key]?.start || '09:00'}
                                            onChange={(e) => handleTimeChange(day.key, 'start', e.target.value)}
                                            disabled={!workingHours.workingDays.includes(day.key)}
                                        />
                                        <span>hasta</span>
                                        <input
                                            type="time"
                                            value={workingHours.workingHours[day.key]?.end || '18:00'}
                                            onChange={(e) => handleTimeChange(day.key, 'end', e.target.value)}
                                            disabled={!workingHours.workingDays.includes(day.key)}
                                        />
                                    </div>
                                ))}
                            </div>
                        </div>

                        <button type="submit" className="btn btn-primary" disabled={isLoading}>
                            {isLoading ? 'Guardando...' : 'Guardar Horarios'}
                        </button>
                    </form>
                )}

                {activeTab === 'payments' && (
                    <form onSubmit={handlePaymentSettingsSubmit} className="settings-form">
                        <h3>Configuración de Pagos</h3>
                        
                        <div className="form-section">
                            <label className="checkbox-label">
                                <input
                                    type="checkbox"
                                    checked={paymentSettings.acceptsAdvancePayments}
                                    onChange={(e) => setPaymentSettings(prev => ({
                                        ...prev,
                                        acceptsAdvancePayments: e.target.checked
                                    }))}
                                />
                                <span>Aceptar pagos anticipados</span>
                            </label>

                            {paymentSettings.acceptsAdvancePayments && (
                                <div className="form-group">
                                    <label>Porcentaje de pago anticipado (%)</label>
                                    <input
                                        type="number"
                                        min="1"
                                        max="100"
                                        value={paymentSettings.advancePaymentPercentage}
                                        onChange={(e) => setPaymentSettings(prev => ({
                                            ...prev,
                                            advancePaymentPercentage: parseInt(e.target.value)
                                        }))}
                                    />
                                </div>
                            )}
                        </div>

                        <div className="form-section">
                            <h4>Pasarelas de Pago</h4>
                            <div className="payment-gateways">
                                <label className="checkbox-label">
                                    <input
                                        type="checkbox"
                                        checked={paymentSettings.paymentGateways.includes('mercadopago')}
                                        onChange={() => handlePaymentGatewayToggle('mercadopago')}
                                    />
                                    <span>MercadoPago</span>
                                </label>

                                {paymentSettings.paymentGateways.includes('mercadopago') && (
                                    <div className="form-group">
                                        <label>Access Token de MercadoPago</label>
                                        <input
                                            type="password"
                                            value={paymentSettings.mercadoPagoAccessToken}
                                            onChange={(e) => setPaymentSettings(prev => ({
                                                ...prev,
                                                mercadoPagoAccessToken: e.target.value
                                            }))}
                                            placeholder="APP_USR-..."
                                        />
                                    </div>
                                )}

                                <label className="checkbox-label">
                                    <input
                                        type="checkbox"
                                        checked={paymentSettings.paymentGateways.includes('stripe')}
                                        onChange={() => handlePaymentGatewayToggle('stripe')}
                                    />
                                    <span>Stripe</span>
                                </label>

                                {paymentSettings.paymentGateways.includes('stripe') && (
                                    <div className="form-group">
                                        <label>Secret Key de Stripe</label>
                                        <input
                                            type="password"
                                            value={paymentSettings.stripeSecretKey}
                                            onChange={(e) => setPaymentSettings(prev => ({
                                                ...prev,
                                                stripeSecretKey: e.target.value
                                            }))}
                                            placeholder="sk_live_..."
                                        />
                                    </div>
                                )}
                            </div>
                        </div>

                        <button type="submit" className="btn btn-primary" disabled={isLoading}>
                            {isLoading ? 'Guardando...' : 'Guardar Configuración'}
                        </button>
                    </form>
                )}

                {activeTab === 'notifications' && (
                    <form onSubmit={handleNotificationSettingsSubmit} className="settings-form">
                        <h3>Configuración de Notificaciones</h3>
                        
                        <div className="form-section">
                            <h4>Recordatorios por Email</h4>
                            <label className="checkbox-label">
                                <input
                                    type="checkbox"
                                    checked={notificationSettings.sendEmailReminders}
                                    onChange={(e) => setNotificationSettings(prev => ({
                                        ...prev,
                                        sendEmailReminders: e.target.checked
                                    }))}
                                />
                                <span>Enviar recordatorios por email</span>
                            </label>

                            {notificationSettings.sendEmailReminders && (
                                <div className="form-group">
                                    <label>Horas antes de la cita para enviar recordatorio</label>
                                    <select
                                        value={notificationSettings.emailReminderHours}
                                        onChange={(e) => setNotificationSettings(prev => ({
                                            ...prev,
                                            emailReminderHours: parseInt(e.target.value)
                                        }))}
                                    >
                                        <option value={1}>1 hora antes</option>
                                        <option value={2}>2 horas antes</option>
                                        <option value={6}>6 horas antes</option>
                                        <option value={12}>12 horas antes</option>
                                        <option value={24}>24 horas antes</option>
                                        <option value={48}>48 horas antes</option>
                                    </select>
                                </div>
                            )}
                        </div>

                        <div className="form-section">
                            <h4>Recordatorios por WhatsApp</h4>
                            <label className="checkbox-label">
                                <input
                                    type="checkbox"
                                    checked={notificationSettings.sendWhatsAppReminders}
                                    onChange={(e) => setNotificationSettings(prev => ({
                                        ...prev,
                                        sendWhatsAppReminders: e.target.checked
                                    }))}
                                />
                                <span>Enviar recordatorios por WhatsApp</span>
                            </label>

                            {notificationSettings.sendWhatsAppReminders && (
                                <>
                                    <div className="form-group">
                                        <label>Horas antes de la cita para enviar recordatorio</label>
                                        <select
                                            value={notificationSettings.whatsappReminderHours}
                                            onChange={(e) => setNotificationSettings(prev => ({
                                                ...prev,
                                                whatsappReminderHours: parseInt(e.target.value)
                                            }))}
                                        >
                                            <option value={1}>1 hora antes</option>
                                            <option value={2}>2 horas antes</option>
                                            <option value={6}>6 horas antes</option>
                                            <option value={12}>12 horas antes</option>
                                        </select>
                                    </div>

                                    <div className="form-group">
                                        <label>Token de WhatsApp Business API</label>
                                        <input
                                            type="password"
                                            value={notificationSettings.whatsappBusinessApiToken}
                                            onChange={(e) => setNotificationSettings(prev => ({
                                                ...prev,
                                                whatsappBusinessApiToken: e.target.value
                                            }))}
                                            placeholder="Bearer token..."
                                        />
                                        <small>Obtén tu token en WhatsApp Business API</small>
                                    </div>
                                </>
                            )}
                        </div>

                        <button type="submit" className="btn btn-primary" disabled={isLoading}>
                            {isLoading ? 'Guardando...' : 'Guardar Configuración'}
                        </button>
                    </form>
                )}
            </div>
        </div>
    );
};

export default BusinessSettingsManager;
