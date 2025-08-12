import React, { useState, useEffect } from 'react';
import { 
    BusinessProfile, 
    CreateBusinessProfileRequest, 
    UpdateBusinessProfileRequest 
} from '../../types';
import { businessProfileService } from '../../services/businessProfileService';
import './BusinessProfileManager.css';

interface BusinessProfileManagerProps {
    adminId: string;
}

const BusinessProfileManager: React.FC<BusinessProfileManagerProps> = ({ adminId }) => {
    const [profile, setProfile] = useState<BusinessProfile | null>(null);
    const [isEditing, setIsEditing] = useState(false);
    const [isLoading, setIsLoading] = useState(true);
    const [isCreating, setIsCreating] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [successMessage, setSuccessMessage] = useState<string | null>(null);

    const [formData, setFormData] = useState<CreateBusinessProfileRequest>({
        businessName: '',
        description: '',
        address: '',
        phone: '',
        email: '',
        website: '',
        timezone: 'UTC-5',
        currency: 'COP',
        primaryColor: '#2563eb',
        secondaryColor: '#f3f4f6'
    });

    useEffect(() => {
        loadProfile();
    }, [adminId]);

    const loadProfile = async () => {
        try {
            setIsLoading(true);
            const profileData = await businessProfileService.getByAdminId(adminId);
            setProfile(profileData);
            setFormData({
                businessName: profileData.businessName,
                description: profileData.description,
                address: profileData.address,
                phone: profileData.phone,
                email: profileData.email,
                website: profileData.website || '',
                timezone: profileData.timezone,
                currency: profileData.currency,
                primaryColor: profileData.primaryColor,
                secondaryColor: profileData.secondaryColor
            });
        } catch (error: any) {
            if (error.response?.status === 404) {
                // No existe perfil, mostrar formulario de creación
                setProfile(null);
                setIsCreating(true);
            } else {
                setError('Error al cargar el perfil del negocio');
            }
        } finally {
            setIsLoading(false);
        }
    };

    const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
        const { name, value } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        setSuccessMessage(null);

        try {
            if (isCreating) {
                const newProfile = await businessProfileService.create(formData);
                setProfile(newProfile);
                setIsCreating(false);
                setSuccessMessage('Perfil de negocio creado exitosamente');
            } else {
                const updatedProfile = await businessProfileService.update(profile!.id, formData);
                setProfile(updatedProfile);
                setIsEditing(false);
                setSuccessMessage('Perfil de negocio actualizado exitosamente');
            }
        } catch (error) {
            setError(isCreating ? 'Error al crear el perfil' : 'Error al actualizar el perfil');
        }
    };

    const handleCancel = () => {
        if (isCreating) {
            setIsCreating(false);
        } else {
            setIsEditing(false);
            // Restaurar datos originales
            if (profile) {
                setFormData({
                    businessName: profile.businessName,
                    description: profile.description,
                    address: profile.address,
                    phone: profile.phone,
                    email: profile.email,
                    website: profile.website || '',
                    timezone: profile.timezone,
                    currency: profile.currency,
                    primaryColor: profile.primaryColor,
                    secondaryColor: profile.secondaryColor
                });
            }
        }
    };

    if (isLoading) {
        return (
            <div className="business-profile-manager loading">
                <div className="spinner"></div>
                <p>Cargando perfil del negocio...</p>
            </div>
        );
    }

    return (
        <div className="business-profile-manager">
            <div className="header">
                <h2>
                    {isCreating ? 'Crear Perfil de Negocio' : 
                     isEditing ? 'Editar Perfil de Negocio' : 'Perfil de Negocio'}
                </h2>
                {profile && !isEditing && (
                    <button 
                        className="btn btn-primary"
                        onClick={() => setIsEditing(true)}
                    >
                        Editar Perfil
                    </button>
                )}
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

            {(isCreating || isEditing) ? (
                <form onSubmit={handleSubmit} className="profile-form">
                    <div className="form-section">
                        <h3>Información Básica</h3>
                        
                        <div className="form-group">
                            <label htmlFor="businessName">Nombre del Negocio *</label>
                            <input
                                type="text"
                                id="businessName"
                                name="businessName"
                                value={formData.businessName}
                                onChange={handleInputChange}
                                required
                                placeholder="Ej: Salón de Belleza María"
                            />
                        </div>

                        <div className="form-group">
                            <label htmlFor="description">Descripción</label>
                            <textarea
                                id="description"
                                name="description"
                                value={formData.description}
                                onChange={handleInputChange}
                                rows={3}
                                placeholder="Describe tu negocio..."
                            />
                        </div>

                        <div className="form-row">
                            <div className="form-group">
                                <label htmlFor="phone">Teléfono *</label>
                                <input
                                    type="tel"
                                    id="phone"
                                    name="phone"
                                    value={formData.phone}
                                    onChange={handleInputChange}
                                    required
                                    placeholder="+57 300 123 4567"
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="email">Email *</label>
                                <input
                                    type="email"
                                    id="email"
                                    name="email"
                                    value={formData.email}
                                    onChange={handleInputChange}
                                    required
                                    placeholder="contacto@minegocio.com"
                                />
                            </div>
                        </div>

                        <div className="form-group">
                            <label htmlFor="address">Dirección *</label>
                            <input
                                type="text"
                                id="address"
                                name="address"
                                value={formData.address}
                                onChange={handleInputChange}
                                required
                                placeholder="Calle 123 #45-67, Bogotá"
                            />
                        </div>

                        <div className="form-group">
                            <label htmlFor="website">Sitio Web</label>
                            <input
                                type="url"
                                id="website"
                                name="website"
                                value={formData.website}
                                onChange={handleInputChange}
                                placeholder="https://www.minegocio.com"
                            />
                        </div>
                    </div>

                    <div className="form-section">
                        <h3>Configuración Regional</h3>
                        
                        <div className="form-row">
                            <div className="form-group">
                                <label htmlFor="timezone">Zona Horaria</label>
                                <select
                                    id="timezone"
                                    name="timezone"
                                    value={formData.timezone}
                                    onChange={handleInputChange}
                                >
                                    <option value="UTC-5">UTC-5 (Colombia)</option>
                                    <option value="UTC-6">UTC-6 (México Centro)</option>
                                    <option value="UTC-3">UTC-3 (Argentina)</option>
                                    <option value="UTC-4">UTC-4 (Venezuela)</option>
                                </select>
                            </div>

                            <div className="form-group">
                                <label htmlFor="currency">Moneda</label>
                                <select
                                    id="currency"
                                    name="currency"
                                    value={formData.currency}
                                    onChange={handleInputChange}
                                >
                                    <option value="COP">COP (Peso Colombiano)</option>
                                    <option value="MXN">MXN (Peso Mexicano)</option>
                                    <option value="ARS">ARS (Peso Argentino)</option>
                                    <option value="USD">USD (Dólar)</option>
                                </select>
                            </div>
                        </div>
                    </div>

                    <div className="form-section">
                        <h3>Personalización de Marca</h3>
                        
                        <div className="form-row">
                            <div className="form-group">
                                <label htmlFor="primaryColor">Color Primario</label>
                                <div className="color-input-group">
                                    <input
                                        type="color"
                                        id="primaryColor"
                                        name="primaryColor"
                                        value={formData.primaryColor}
                                        onChange={handleInputChange}
                                    />
                                    <input
                                        type="text"
                                        value={formData.primaryColor}
                                        onChange={handleInputChange}
                                        name="primaryColor"
                                        placeholder="#2563eb"
                                    />
                                </div>
                            </div>

                            <div className="form-group">
                                <label htmlFor="secondaryColor">Color Secundario</label>
                                <div className="color-input-group">
                                    <input
                                        type="color"
                                        id="secondaryColor"
                                        name="secondaryColor"
                                        value={formData.secondaryColor}
                                        onChange={handleInputChange}
                                    />
                                    <input
                                        type="text"
                                        value={formData.secondaryColor}
                                        onChange={handleInputChange}
                                        name="secondaryColor"
                                        placeholder="#f3f4f6"
                                    />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div className="form-actions">
                        <button type="button" className="btn btn-secondary" onClick={handleCancel}>
                            Cancelar
                        </button>
                        <button type="submit" className="btn btn-primary">
                            {isCreating ? 'Crear Perfil' : 'Guardar Cambios'}
                        </button>
                    </div>
                </form>
            ) : profile ? (
                <div className="profile-display">
                    <div className="profile-card">
                        <div className="profile-header">
                            <div className="business-info">
                                <h3>{profile.businessName}</h3>
                                <p className="description">{profile.description}</p>
                            </div>
                            <div className="brand-colors">
                                <div 
                                    className="color-sample primary"
                                    style={{ backgroundColor: profile.primaryColor }}
                                    title="Color Primario"
                                ></div>
                                <div 
                                    className="color-sample secondary"
                                    style={{ backgroundColor: profile.secondaryColor }}
                                    title="Color Secundario"
                                ></div>
                            </div>
                        </div>

                        <div className="profile-details">
                            <div className="detail-group">
                                <h4>Información de Contacto</h4>
                                <div className="detail-item">
                                    <span className="label">Teléfono:</span>
                                    <span className="value">{profile.phone}</span>
                                </div>
                                <div className="detail-item">
                                    <span className="label">Email:</span>
                                    <span className="value">{profile.email}</span>
                                </div>
                                <div className="detail-item">
                                    <span className="label">Dirección:</span>
                                    <span className="value">{profile.address}</span>
                                </div>
                                {profile.website && (
                                    <div className="detail-item">
                                        <span className="label">Sitio Web:</span>
                                        <span className="value">
                                            <a href={profile.website} target="_blank" rel="noopener noreferrer">
                                                {profile.website}
                                            </a>
                                        </span>
                                    </div>
                                )}
                            </div>

                            <div className="detail-group">
                                <h4>Configuración</h4>
                                <div className="detail-item">
                                    <span className="label">Zona Horaria:</span>
                                    <span className="value">{profile.timezone}</span>
                                </div>
                                <div className="detail-item">
                                    <span className="label">Moneda:</span>
                                    <span className="value">{profile.currency}</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            ) : (
                <div className="no-profile">
                    <div className="empty-state">
                        <h3>No tienes un perfil de negocio configurado</h3>
                        <p>Crea tu perfil de negocio para empezar a usar todas las funcionalidades de Here</p>
                        <button 
                            className="btn btn-primary"
                            onClick={() => setIsCreating(true)}
                        >
                            Crear Perfil de Negocio
                        </button>
                    </div>
                </div>
            )}
        </div>
    );
};

export default BusinessProfileManager;
