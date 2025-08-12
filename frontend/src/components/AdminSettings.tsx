import React, { useState, useEffect } from 'react';
import { adminService } from '../services/adminService';
import type { NotificationTemplate } from '../services/adminService';
import './AdminSettings.css';

interface AdminSettingsProps {
  businessId: string;
}

const AdminSettings: React.FC<AdminSettingsProps> = ({ businessId }) => {
  const [templates, setTemplates] = useState<NotificationTemplate[]>([]);
  const [selectedTemplate, setSelectedTemplate] = useState<NotificationTemplate | null>(null);
  const [isEditing, setIsEditing] = useState(false);
  const [isCreating, setIsCreating] = useState(false);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [formData, setFormData] = useState({
    type: '',
    channel: 'email',
    subject: '',
    message: '',
    isActive: true
  });

  const templateTypes = [
    { value: 'confirmation', label: 'Confirmación de Cita', icon: '✅' },
    { value: 'reminder', label: 'Recordatorio', icon: '⏰' },
    { value: 'cancellation', label: 'Cancelación', icon: '❌' },
    { value: 'payment_pending', label: 'Pago Pendiente', icon: '💳' },
    { value: 'payment_confirmed', label: 'Pago Confirmado', icon: '✨' },
    { value: 'welcome', label: 'Bienvenida', icon: '👋' }
  ];

  const channelTypes = [
    { value: 'email', label: 'Email', icon: '📧' },
    { value: 'sms', label: 'SMS', icon: '📱' },
    { value: 'whatsapp', label: 'WhatsApp', icon: '💬' }
  ];

  useEffect(() => {
    loadTemplates();
  }, [businessId]);

  const loadTemplates = async () => {
    if (!businessId) return;
    
    setLoading(true);
    setError(null);
    
    try {
      const templatesData = await adminService.getNotificationTemplates(businessId);
      setTemplates(templatesData);
    } catch (err) {
      console.error('Error loading templates:', err);
      setError('Error al cargar las plantillas de notificación');
    } finally {
      setLoading(false);
    }
  };

  const handleTemplateSelect = (template: NotificationTemplate) => {
    setSelectedTemplate(template);
    setFormData({
      type: template.type,
      channel: template.channel,
      subject: template.subject,
      message: template.message,
      isActive: template.isActive
    });
    setIsEditing(false);
    setIsCreating(false);
  };

  const handleEdit = () => {
    setIsEditing(true);
  };

  const handleCreate = () => {
    setIsCreating(true);
    setSelectedTemplate(null);
    setFormData({
      type: '',
      channel: 'email',
      subject: '',
      message: '',
      isActive: true
    });
  };

  const handleSave = async () => {
    if (!formData.type || !formData.subject || !formData.message) {
      setError('Por favor completa todos los campos obligatorios');
      return;
    }

    setSaving(true);
    setError(null);

    try {
      if (isCreating) {
        await adminService.createNotificationTemplate({
          businessId,
          type: formData.type,
          channel: formData.channel,
          subject: formData.subject,
          message: formData.message,
          isActive: formData.isActive
        });
      } else if (selectedTemplate) {
        await adminService.updateNotificationTemplate(selectedTemplate.id, {
          type: formData.type,
          channel: formData.channel,
          subject: formData.subject,
          message: formData.message,
          isActive: formData.isActive
        });
      }

      await loadTemplates();
      setIsEditing(false);
      setIsCreating(false);
    } catch (err) {
      console.error('Error saving template:', err);
      setError('Error al guardar la plantilla');
    } finally {
      setSaving(false);
    }
  };

  const handleCancel = () => {
    setIsEditing(false);
    setIsCreating(false);
    if (selectedTemplate) {
      setFormData({
        type: selectedTemplate.type,
        channel: selectedTemplate.channel,
        subject: selectedTemplate.subject,
        message: selectedTemplate.message,
        isActive: selectedTemplate.isActive
      });
    }
  };

  const getTemplateTypeLabel = (type: string) => {
    const templateType = templateTypes.find(t => t.value === type);
    return templateType ? templateType.label : type;
  };

  const getTemplateTypeIcon = (type: string) => {
    const templateType = templateTypes.find(t => t.value === type);
    return templateType ? templateType.icon : '📄';
  };

  const getChannelIcon = (channel: string) => {
    const channelType = channelTypes.find(c => c.value === channel);
    return channelType ? channelType.icon : '📧';
  };

  if (loading) {
    return (
      <div className="admin-settings">
        <div className="loading">
          <div className="loading-spinner"></div>
          <p>Cargando configuraciones...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="admin-settings">
      <div className="settings-header">
        <h2>Configuraciones</h2>
        <button onClick={handleCreate} className="btn btn-primary">
          + Nueva Plantilla
        </button>
      </div>

      {error && (
        <div className="error-message">
          <p>{error}</p>
          <button onClick={() => setError(null)} className="error-close">×</button>
        </div>
      )}

      <div className="settings-content">
        {/* Templates List */}
        <div className="templates-section">
          <h3>Plantillas de Notificación</h3>
          <div className="templates-grid">
            {templates.map((template) => (
              <div
                key={template.id}
                className={`template-card ${selectedTemplate?.id === template.id ? 'selected' : ''}`}
                onClick={() => handleTemplateSelect(template)}
              >
                <div className="template-header">
                  <div className="template-icon">
                    {getTemplateTypeIcon(template.type)}
                  </div>
                  <div className="template-info">
                    <h4>{getTemplateTypeLabel(template.type)}</h4>
                    <div className="template-meta">
                      <span className="channel-badge">
                        {getChannelIcon(template.channel)} {template.channel}
                      </span>
                      <span className={`status-badge ${template.isActive ? 'active' : 'inactive'}`}>
                        {template.isActive ? 'Activa' : 'Inactiva'}
                      </span>
                    </div>
                  </div>
                </div>
                <div className="template-preview">
                  <p><strong>Asunto:</strong> {template.subject}</p>
                  <p><strong>Mensaje:</strong> {template.message.substring(0, 100)}...</p>
                </div>
              </div>
            ))}

            {templates.length === 0 && (
              <div className="no-templates">
                <div className="no-templates-icon">📄</div>
                <h4>No hay plantillas configuradas</h4>
                <p>Crea tu primera plantilla de notificación para empezar a comunicarte con tus clientes.</p>
                <button onClick={handleCreate} className="btn btn-primary">
                  Crear Primera Plantilla
                </button>
              </div>
            )}
          </div>
        </div>

        {/* Template Editor */}
        {(selectedTemplate || isCreating) && (
          <div className="template-editor">
            <div className="editor-header">
              <h3>
                {isCreating ? 'Nueva Plantilla' : 
                 isEditing ? 'Editar Plantilla' : 'Ver Plantilla'}
              </h3>
              <div className="editor-actions">
                {!isEditing && !isCreating && (
                  <button onClick={handleEdit} className="btn btn-secondary">
                    ✏️ Editar
                  </button>
                )}
                {(isEditing || isCreating) && (
                  <>
                    <button 
                      onClick={handleCancel} 
                      className="btn btn-secondary"
                      disabled={saving}
                    >
                      Cancelar
                    </button>
                    <button 
                      onClick={handleSave} 
                      className="btn btn-primary"
                      disabled={saving}
                    >
                      {saving ? 'Guardando...' : 'Guardar'}
                    </button>
                  </>
                )}
              </div>
            </div>

            <div className="editor-form">
              <div className="form-row">
                <div className="form-group">
                  <label htmlFor="templateType">Tipo de Plantilla *</label>
                  <select
                    id="templateType"
                    value={formData.type}
                    onChange={(e) => setFormData({...formData, type: e.target.value})}
                    disabled={!isEditing && !isCreating}
                    className="form-select"
                  >
                    <option value="">Seleccionar tipo...</option>
                    {templateTypes.map(type => (
                      <option key={type.value} value={type.value}>
                        {type.icon} {type.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div className="form-group">
                  <label htmlFor="templateChannel">Canal *</label>
                  <select
                    id="templateChannel"
                    value={formData.channel}
                    onChange={(e) => setFormData({...formData, channel: e.target.value})}
                    disabled={!isEditing && !isCreating}
                    className="form-select"
                  >
                    {channelTypes.map(channel => (
                      <option key={channel.value} value={channel.value}>
                        {channel.icon} {channel.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className="form-group">
                <label htmlFor="templateSubject">Asunto *</label>
                <input
                  id="templateSubject"
                  type="text"
                  value={formData.subject}
                  onChange={(e) => setFormData({...formData, subject: e.target.value})}
                  disabled={!isEditing && !isCreating}
                  className="form-input"
                  placeholder="Ej: Confirmación de tu cita en {businessName}"
                />
              </div>

              <div className="form-group">
                <label htmlFor="templateMessage">Mensaje *</label>
                <textarea
                  id="templateMessage"
                  value={formData.message}
                  onChange={(e) => setFormData({...formData, message: e.target.value})}
                  disabled={!isEditing && !isCreating}
                  className="form-textarea"
                  rows={8}
                  placeholder="Escribe tu mensaje aquí. Puedes usar variables como {customerName}, {appointmentDate}, {serviceName}, etc."
                />
              </div>

              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={formData.isActive}
                    onChange={(e) => setFormData({...formData, isActive: e.target.checked})}
                    disabled={!isEditing && !isCreating}
                    className="form-checkbox"
                  />
                  <span className="checkbox-text">Plantilla activa</span>
                </label>
              </div>

              {/* Template Variables Help */}
              <div className="variables-help">
                <h4>Variables Disponibles</h4>
                <div className="variables-grid">
                  <div className="variable-item">
                    <code>{'{customerName}'}</code>
                    <span>Nombre del cliente</span>
                  </div>
                  <div className="variable-item">
                    <code>{'{businessName}'}</code>
                    <span>Nombre del negocio</span>
                  </div>
                  <div className="variable-item">
                    <code>{'{appointmentDate}'}</code>
                    <span>Fecha de la cita</span>
                  </div>
                  <div className="variable-item">
                    <code>{'{appointmentTime}'}</code>
                    <span>Hora de la cita</span>
                  </div>
                  <div className="variable-item">
                    <code>{'{serviceName}'}</code>
                    <span>Nombre del servicio</span>
                  </div>
                  <div className="variable-item">
                    <code>{'{totalAmount}'}</code>
                    <span>Monto total</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default AdminSettings;
