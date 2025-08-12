import React, { useState, useEffect } from 'react';
import { NotificationTemplate, BusinessProfile } from '../../types';
import { notificationService } from '../../services/notificationService';
import './NotificationManager.css';

interface NotificationManagerProps {
    businessProfile?: BusinessProfile;
}

interface NotificationStats {
    totalSent: number;
    successRate: number;
    templatesCount: number;
    pendingNotifications: number;
}

const NotificationManager: React.FC<NotificationManagerProps> = ({ businessProfile }) => {
    const [activeTab, setActiveTab] = useState<'templates' | 'history' | 'settings'>('templates');
    const [templates, setTemplates] = useState<NotificationTemplate[]>([]);
    const [stats, setStats] = useState<NotificationStats>({
        totalSent: 0,
        successRate: 0,
        templatesCount: 0,
        pendingNotifications: 0
    });
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [selectedTemplate, setSelectedTemplate] = useState<NotificationTemplate | null>(null);
    const [showTemplateModal, setShowTemplateModal] = useState(false);
    const [showTestModal, setShowTestModal] = useState(false);
    const [templateForm, setTemplateForm] = useState({
        name: '',
        type: 'appointment_confirmation' as any,
        subject: '',
        content: '',
        variables: [] as string[]
    });
    const [testData, setTestData] = useState({
        recipient: '',
        channel: 'email' as 'email' | 'sms' | 'whatsapp',
        templateId: ''
    });

    const templateTypes = [
        { value: 'appointment_confirmation', label: 'Confirmación de Cita' },
        { value: 'appointment_reminder', label: 'Recordatorio de Cita' },
        { value: 'appointment_cancelled', label: 'Cita Cancelada' },
        { value: 'payment_confirmation', label: 'Confirmación de Pago' },
        { value: 'welcome', label: 'Bienvenida' },
        { value: 'custom', label: 'Personalizado' }
    ];

    const availableVariables = [
        '{{customerName}}',
        '{{businessName}}',
        '{{appointmentDate}}',
        '{{appointmentTime}}',
        '{{serviceName}}',
        '{{amount}}',
        '{{paymentMethod}}',
        '{{businessPhone}}',
        '{{businessEmail}}',
        '{{businessAddress}}'
    ];

    useEffect(() => {
        if (businessProfile?.id) {
            loadTemplates();
            loadStats();
        }
    }, [businessProfile?.id]);

    const loadTemplates = async () => {
        if (!businessProfile?.id) return;
        setLoading(true);
        try {
            const templatesData = await notificationService.templates.getByBusiness(businessProfile.id);
            setTemplates(templatesData);
        } catch (err) {
            setError('Error loading templates');
            console.error('Error loading templates:', err);
        } finally {
            setLoading(false);
        }
    };

    const loadStats = async () => {
        if (!businessProfile?.id) return;
        try {
            const statsData = await notificationService.getNotificationStats(businessProfile.id);
            setStats(statsData);
        } catch (err) {
            console.error('Error loading notification stats:', err);
        }
    };

    const handleCreateTemplate = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!businessProfile?.id) return;

        try {
            const template = {
                ...templateForm,
                businessId: businessProfile.id
            };

            if (selectedTemplate) {
                await notificationService.updateTemplate(selectedTemplate.id!, template);
            } else {
                await notificationService.createTemplate(template);
            }

            await loadTemplates();
            resetTemplateForm();
            setShowTemplateModal(false);
        } catch (err) {
            setError('Error saving template');
            console.error('Error saving template:', err);
        }
    };

    const handleDeleteTemplate = async (templateId: string) => {
        if (!window.confirm('¿Está seguro de que desea eliminar esta plantilla?')) return;

        try {
            await notificationService.deleteTemplate(templateId);
            await loadTemplates();
        } catch (err) {
            setError('Error deleting template');
            console.error('Error deleting template:', err);
        }
    };

    const handleTestNotification = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!businessProfile?.id) return;

        try {
            await notificationService.sendTestNotification({
                businessId: businessProfile.id,
                templateId: testData.templateId,
                recipient: testData.recipient,
                channel: testData.channel
            });

            setShowTestModal(false);
            alert('Notificación de prueba enviada exitosamente');
        } catch (err) {
            setError('Error sending test notification');
            console.error('Error sending test notification:', err);
        }
    };

    const resetTemplateForm = () => {
        setTemplateForm({
            name: '',
            type: 'appointment_confirmation',
            subject: '',
            content: '',
            variables: []
        });
        setSelectedTemplate(null);
    };

    const editTemplate = (template: NotificationTemplate) => {
        setSelectedTemplate(template);
        setTemplateForm({
            name: template.name,
            type: template.type,
            subject: template.subject || '',
            content: template.content,
            variables: template.variables || []
        });
        setShowTemplateModal(true);
    };

    const insertVariable = (variable: string) => {
        const textarea = document.getElementById('template-content') as HTMLTextAreaElement;
        if (textarea) {
            const start = textarea.selectionStart;
            const end = textarea.selectionEnd;
            const text = templateForm.content;
            const newText = text.substring(0, start) + variable + text.substring(end);
            setTemplateForm({ ...templateForm, content: newText });
            
            // Mantener el foco y posición del cursor
            setTimeout(() => {
                textarea.focus();
                textarea.setSelectionRange(start + variable.length, start + variable.length);
            }, 0);
        }
    };

    if (!businessProfile) {
        return (
            <div className="notification-manager">
                <div className="no-profile-message">
                    <h3>Configure su perfil de negocio</h3>
                    <p>Debe configurar su perfil de negocio antes de gestionar notificaciones</p>
                </div>
            </div>
        );
    }

    return (
        <div className="notification-manager">
            <div className="notification-header">
                <h2>Gestión de Notificaciones</h2>
                <div className="header-actions">
                    <button 
                        className="btn btn-secondary"
                        onClick={() => setShowTestModal(true)}
                    >
                        <span className="btn-icon">🧪</span>
                        Probar Notificación
                    </button>
                    <button 
                        className="btn btn-primary"
                        onClick={() => {
                            resetTemplateForm();
                            setShowTemplateModal(true);
                        }}
                    >
                        <span className="btn-icon">➕</span>
                        Nueva Plantilla
                    </button>
                </div>
            </div>

            {error && (
                <div className="alert alert-error">
                    {error}
                </div>
            )}

            {/* Stats Bar */}
            <div className="stats-bar">
                <div className="stat-item">
                    <div className="stat-icon">📧</div>
                    <div className="stat-info">
                        <div className="stat-value">{stats.totalSent}</div>
                        <div className="stat-label">Enviadas</div>
                    </div>
                </div>
                <div className="stat-item">
                    <div className="stat-icon">✅</div>
                    <div className="stat-info">
                        <div className="stat-value">{stats.successRate}%</div>
                        <div className="stat-label">Éxito</div>
                    </div>
                </div>
                <div className="stat-item">
                    <div className="stat-icon">📋</div>
                    <div className="stat-info">
                        <div className="stat-value">{stats.templatesCount}</div>
                        <div className="stat-label">Plantillas</div>
                    </div>
                </div>
                <div className="stat-item">
                    <div className="stat-icon">⏳</div>
                    <div className="stat-info">
                        <div className="stat-value">{stats.pendingNotifications}</div>
                        <div className="stat-label">Pendientes</div>
                    </div>
                </div>
            </div>

            <div className="notification-tabs">
                <button 
                    className={`tab-btn ${activeTab === 'templates' ? 'active' : ''}`}
                    onClick={() => setActiveTab('templates')}
                >
                    <span className="tab-icon">📋</span>
                    Plantillas ({templates.length})
                </button>
                <button 
                    className={`tab-btn ${activeTab === 'history' ? 'active' : ''}`}
                    onClick={() => setActiveTab('history')}
                >
                    <span className="tab-icon">📊</span>
                    Historial
                </button>
                <button 
                    className={`tab-btn ${activeTab === 'settings' ? 'active' : ''}`}
                    onClick={() => setActiveTab('settings')}
                >
                    <span className="tab-icon">⚙️</span>
                    Configuración
                </button>
            </div>

            <div className="tab-content">
                {activeTab === 'templates' && (
                    <div className="templates-section">
                        {loading ? (
                            <div className="loading-container">
                                <div className="spinner"></div>
                                <p>Cargando plantillas...</p>
                            </div>
                        ) : templates.length === 0 ? (
                            <div className="empty-state">
                                <div className="empty-icon">📋</div>
                                <h3>No hay plantillas creadas</h3>
                                <p>Cree plantillas para automatizar sus notificaciones</p>
                            </div>
                        ) : (
                            <div className="templates-grid">
                                {templates.map(template => (
                                    <div key={template.id} className="template-card">
                                        <div className="template-header">
                                            <div className="template-name">{template.name}</div>
                                            <div className="template-type">
                                                {templateTypes.find(t => t.value === template.type)?.label}
                                            </div>
                                        </div>
                                        <div className="template-preview">
                                            {template.subject && (
                                                <div className="template-subject">
                                                    <strong>Asunto:</strong> {template.subject}
                                                </div>
                                            )}
                                            <div className="template-content">
                                                {template.content.substring(0, 150)}
                                                {template.content.length > 150 && '...'}
                                            </div>
                                        </div>
                                        <div className="template-meta">
                                            <div className="template-variables">
                                                Variables: {template.variables?.length || 0}
                                            </div>
                                            <div className="template-channels">
                                                {template.channels?.map(channel => (
                                                    <span key={channel} className="channel-badge">
                                                        {channel === 'email' ? '📧' :
                                                         channel === 'sms' ? '📱' :
                                                         channel === 'whatsapp' ? '💬' : '📢'}
                                                    </span>
                                                ))}
                                            </div>
                                        </div>
                                        <div className="template-actions">
                                            <button 
                                                className="btn btn-secondary btn-sm"
                                                onClick={() => editTemplate(template)}
                                            >
                                                Editar
                                            </button>
                                            <button 
                                                className="btn btn-secondary btn-sm"
                                                onClick={() => {
                                                    setTestData({ ...testData, templateId: template.id! });
                                                    setShowTestModal(true);
                                                }}
                                            >
                                                Probar
                                            </button>
                                            <button 
                                                className="btn btn-danger btn-sm"
                                                onClick={() => handleDeleteTemplate(template.id!)}
                                            >
                                                Eliminar
                                            </button>
                                        </div>
                                    </div>
                                ))}
                            </div>
                        )}
                    </div>
                )}

                {activeTab === 'history' && (
                    <div className="coming-soon">
                        <h3>Historial de Notificaciones</h3>
                        <p>Esta funcionalidad estará disponible próximamente.</p>
                        <p>Aquí podrá ver el historial completo de notificaciones enviadas.</p>
                        <p className="coming-soon-text">Próximamente</p>
                    </div>
                )}

                {activeTab === 'settings' && (
                    <div className="coming-soon">
                        <h3>Configuración de Notificaciones</h3>
                        <p>Esta funcionalidad estará disponible próximamente.</p>
                        <p>Aquí podrá configurar proveedores de email, SMS y WhatsApp.</p>
                        <p className="coming-soon-text">Próximamente</p>
                    </div>
                )}
            </div>

            {/* Template Modal */}
            {showTemplateModal && (
                <div className="modal-overlay" onClick={() => setShowTemplateModal(false)}>
                    <div className="modal-content large" onClick={e => e.stopPropagation()}>
                        <div className="modal-header">
                            <h3>{selectedTemplate ? 'Editar Plantilla' : 'Nueva Plantilla'}</h3>
                            <button 
                                className="modal-close"
                                onClick={() => setShowTemplateModal(false)}
                            >
                                ×
                            </button>
                        </div>
                        <form onSubmit={handleCreateTemplate} className="modal-body">
                            <div className="form-row">
                                <div className="form-group">
                                    <label>Nombre de la Plantilla:</label>
                                    <input
                                        type="text"
                                        value={templateForm.name}
                                        onChange={e => setTemplateForm({...templateForm, name: e.target.value})}
                                        required
                                    />
                                </div>
                                <div className="form-group">
                                    <label>Tipo:</label>
                                    <select
                                        value={templateForm.type}
                                        onChange={e => setTemplateForm({...templateForm, type: e.target.value as any})}
                                        required
                                    >
                                        {templateTypes.map(type => (
                                            <option key={type.value} value={type.value}>
                                                {type.label}
                                            </option>
                                        ))}
                                    </select>
                                </div>
                            </div>

                            <div className="form-group">
                                <label>Asunto (solo para email):</label>
                                <input
                                    type="text"
                                    value={templateForm.subject}
                                    onChange={e => setTemplateForm({...templateForm, subject: e.target.value})}
                                    placeholder="Asunto del email"
                                />
                            </div>

                            <div className="template-editor">
                                <div className="editor-toolbar">
                                    <label>Contenido del Mensaje:</label>
                                    <div className="variables-menu">
                                        <span>Variables disponibles:</span>
                                        {availableVariables.map(variable => (
                                            <button
                                                key={variable}
                                                type="button"
                                                className="variable-btn"
                                                onClick={() => insertVariable(variable)}
                                                title={`Insertar ${variable}`}
                                            >
                                                {variable}
                                            </button>
                                        ))}
                                    </div>
                                </div>
                                <textarea
                                    id="template-content"
                                    value={templateForm.content}
                                    onChange={e => setTemplateForm({...templateForm, content: e.target.value})}
                                    placeholder="Escriba el contenido de su mensaje aquí..."
                                    rows={8}
                                    required
                                />
                            </div>

                            <div className="template-preview-section">
                                <h4>Vista Previa:</h4>
                                <div className="preview-content">
                                    {templateForm.subject && (
                                        <div className="preview-subject">
                                            <strong>Asunto:</strong> {templateForm.subject}
                                        </div>
                                    )}
                                    <div className="preview-message">
                                        {templateForm.content || 'El contenido aparecerá aquí...'}
                                    </div>
                                </div>
                            </div>

                            <div className="modal-actions">
                                <button type="button" className="btn btn-secondary" onClick={() => setShowTemplateModal(false)}>
                                    Cancelar
                                </button>
                                <button type="submit" className="btn btn-primary">
                                    {selectedTemplate ? 'Actualizar' : 'Crear'} Plantilla
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}

            {/* Test Notification Modal */}
            {showTestModal && (
                <div className="modal-overlay" onClick={() => setShowTestModal(false)}>
                    <div className="modal-content" onClick={e => e.stopPropagation()}>
                        <div className="modal-header">
                            <h3>Probar Notificación</h3>
                            <button 
                                className="modal-close"
                                onClick={() => setShowTestModal(false)}
                            >
                                ×
                            </button>
                        </div>
                        <form onSubmit={handleTestNotification} className="modal-body">
                            <div className="form-group">
                                <label>Plantilla:</label>
                                <select
                                    value={testData.templateId}
                                    onChange={e => setTestData({...testData, templateId: e.target.value})}
                                    required
                                >
                                    <option value="">Seleccione una plantilla</option>
                                    {templates.map(template => (
                                        <option key={template.id} value={template.id}>
                                            {template.name}
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="form-group">
                                <label>Canal:</label>
                                <select
                                    value={testData.channel}
                                    onChange={e => setTestData({...testData, channel: e.target.value as any})}
                                    required
                                >
                                    <option value="email">📧 Email</option>
                                    <option value="sms">📱 SMS</option>
                                    <option value="whatsapp">💬 WhatsApp</option>
                                </select>
                            </div>

                            <div className="form-group">
                                <label>
                                    {testData.channel === 'email' ? 'Email de destino:' :
                                     testData.channel === 'sms' ? 'Número de teléfono:' :
                                     'Número de WhatsApp:'}
                                </label>
                                <input
                                    type={testData.channel === 'email' ? 'email' : 'tel'}
                                    value={testData.recipient}
                                    onChange={e => setTestData({...testData, recipient: e.target.value})}
                                    placeholder={
                                        testData.channel === 'email' ? 'ejemplo@email.com' :
                                        '+1234567890'
                                    }
                                    required
                                />
                            </div>

                            <div className="modal-actions">
                                <button type="button" className="btn btn-secondary" onClick={() => setShowTestModal(false)}>
                                    Cancelar
                                </button>
                                <button type="submit" className="btn btn-primary">
                                    Enviar Prueba
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </div>
    );
};

export default NotificationManager;
