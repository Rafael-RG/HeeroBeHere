import React, { useState, useEffect } from 'react';
import { 
    CustomerProfile, 
    CustomerSegmentStats,
    BusinessProfile 
} from '../../types';
import { customerProfileService } from '../../services/customerProfileService';
import './CustomerManager.css';

interface CustomerManagerProps {
    businessProfile: BusinessProfile;
}

const CustomerManager: React.FC<CustomerManagerProps> = ({ businessProfile }) => {
    const [customers, setCustomers] = useState<CustomerProfile[]>([]);
    const [filteredCustomers, setFilteredCustomers] = useState<CustomerProfile[]>([]);
    const [segmentStats, setSegmentStats] = useState<CustomerSegmentStats[]>([]);
    const [topCustomers, setTopCustomers] = useState<CustomerProfile[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    
    // Filtros y búsqueda
    const [searchTerm, setSearchTerm] = useState('');
    const [selectedSegment, setSelectedSegment] = useState<string>('all');
    const [sortBy, setSortBy] = useState<'name' | 'spent' | 'appointments' | 'lastVisit'>('name');
    const [sortOrder, setSortOrder] = useState<'asc' | 'desc'>('asc');

    // Modal de detalles del cliente
    const [selectedCustomer, setSelectedCustomer] = useState<CustomerProfile | null>(null);
    const [showCustomerModal, setShowCustomerModal] = useState(false);

    useEffect(() => {
        loadCustomerData();
    }, [businessProfile.id]);

    useEffect(() => {
        filterAndSortCustomers();
    }, [customers, searchTerm, selectedSegment, sortBy, sortOrder]);

    const loadCustomerData = async () => {
        try {
            setIsLoading(true);
            setError(null);

            // Cargar datos en paralelo
            const [customersData, segmentStatsData, topCustomersData] = await Promise.all([
                customerProfileService.getByBusiness(businessProfile.id),
                customerProfileService.getSegmentStats(businessProfile.id),
                customerProfileService.getTopCustomers(businessProfile.id, 5)
            ]);

            setCustomers(customersData);
            setSegmentStats(segmentStatsData);
            setTopCustomers(topCustomersData);
        } catch (error) {
            setError('Error al cargar los datos de clientes');
            console.error('Error loading customer data:', error);
        } finally {
            setIsLoading(false);
        }
    };

    const filterAndSortCustomers = () => {
        let filtered = [...customers];

        // Filtrar por término de búsqueda
        if (searchTerm) {
            const term = searchTerm.toLowerCase();
            filtered = filtered.filter(customer => 
                customer.firstName.toLowerCase().includes(term) ||
                customer.lastName.toLowerCase().includes(term) ||
                customer.phone?.toLowerCase().includes(term) ||
                customer.tags?.toLowerCase().includes(term)
            );
        }

        // Filtrar por segmento
        if (selectedSegment !== 'all') {
            filtered = filtered.filter(customer => customer.customerSegment === selectedSegment);
        }

        // Ordenar
        filtered.sort((a, b) => {
            let aValue: any, bValue: any;

            switch (sortBy) {
                case 'name':
                    aValue = `${a.firstName} ${a.lastName}`;
                    bValue = `${b.firstName} ${b.lastName}`;
                    break;
                case 'spent':
                    aValue = a.totalSpent;
                    bValue = b.totalSpent;
                    break;
                case 'appointments':
                    aValue = a.appointmentCount;
                    bValue = b.appointmentCount;
                    break;
                case 'lastVisit':
                    aValue = a.lastAppointmentDate ? new Date(a.lastAppointmentDate) : new Date(0);
                    bValue = b.lastAppointmentDate ? new Date(b.lastAppointmentDate) : new Date(0);
                    break;
                default:
                    aValue = aValue;
                    bValue = bValue;
            }

            if (typeof aValue === 'string') {
                return sortOrder === 'asc' 
                    ? aValue.localeCompare(bValue)
                    : bValue.localeCompare(aValue);
            } else {
                return sortOrder === 'asc' ? aValue - bValue : bValue - aValue;
            }
        });

        setFilteredCustomers(filtered);
    };

    const handleSearchCustomers = async (term: string) => {
        if (term.length >= 2) {
            try {
                const searchResults = await customerProfileService.search(businessProfile.id, term);
                setFilteredCustomers(searchResults);
            } catch (error) {
                console.error('Error searching customers:', error);
            }
        } else {
            filterAndSortCustomers();
        }
    };

    const formatCurrency = (amount: number) => {
        return new Intl.NumberFormat('es-CO', {
            style: 'currency',
            currency: businessProfile.currency
        }).format(amount);
    };

    const formatDate = (date: Date | string) => {
        return new Intl.DateTimeFormat('es-CO', {
            year: 'numeric',
            month: 'short',
            day: 'numeric'
        }).format(new Date(date));
    };

    const getSegmentColor = (segment: string) => {
        switch (segment) {
            case 'VIP': return '#7c3aed';
            case 'Regular': return '#2563eb';
            case 'New': return '#16a34a';
            case 'Inactive': return '#dc2626';
            default: return '#6b7280';
        }
    };

    const openCustomerModal = (customer: CustomerProfile) => {
        setSelectedCustomer(customer);
        setShowCustomerModal(true);
    };

    const closeCustomerModal = () => {
        setSelectedCustomer(null);
        setShowCustomerModal(false);
    };

    if (isLoading) {
        return (
            <div className="customer-manager loading">
                <div className="spinner"></div>
                <p>Cargando datos de clientes...</p>
            </div>
        );
    }

    return (
        <div className="customer-manager">
            <div className="header">
                <h2>Gestión de Clientes</h2>
                <p>Administra y analiza a tus clientes</p>
            </div>

            {error && (
                <div className="alert alert-error">
                    {error}
                </div>
            )}

            {/* Estadísticas de Segmentos */}
            <div className="segment-stats">
                <h3>Estadísticas por Segmento</h3>
                <div className="stats-grid">
                    {segmentStats.map(stat => (
                        <div key={stat.segment} className="stat-card">
                            <div 
                                className="stat-indicator"
                                style={{ backgroundColor: getSegmentColor(stat.segment) }}
                            ></div>
                            <div className="stat-content">
                                <h4>{stat.segment}</h4>
                                <div className="stat-values">
                                    <span className="stat-count">{stat.count} clientes</span>
                                    <span className="stat-revenue">
                                        {formatCurrency(stat.totalSpent)} total
                                    </span>
                                    <span className="stat-average">
                                        {formatCurrency(stat.averageSpent)} promedio
                                    </span>
                                </div>
                            </div>
                        </div>
                    ))}
                </div>
            </div>

            {/* Top Clientes */}
            <div className="top-customers">
                <h3>Top 5 Clientes</h3>
                <div className="top-customers-list">
                    {topCustomers.map((customer, index) => (
                        <div key={customer.id} className="top-customer-item">
                            <span className="rank">#{index + 1}</span>
                            <div className="customer-info">
                                <span className="name">{customer.firstName} {customer.lastName}</span>
                                <span className="stats">
                                    {customer.appointmentCount} citas • {formatCurrency(customer.totalSpent)}
                                </span>
                            </div>
                            <span 
                                className="segment-badge"
                                style={{ backgroundColor: getSegmentColor(customer.customerSegment) }}
                            >
                                {customer.customerSegment}
                            </span>
                        </div>
                    ))}
                </div>
            </div>

            {/* Filtros y Búsqueda */}
            <div className="filters-section">
                <div className="search-box">
                    <input
                        type="text"
                        placeholder="Buscar clientes por nombre, teléfono o etiquetas..."
                        value={searchTerm}
                        onChange={(e) => {
                            setSearchTerm(e.target.value);
                            handleSearchCustomers(e.target.value);
                        }}
                    />
                </div>

                <div className="filters">
                    <select
                        value={selectedSegment}
                        onChange={(e) => setSelectedSegment(e.target.value)}
                    >
                        <option value="all">Todos los segmentos</option>
                        <option value="VIP">VIP</option>
                        <option value="Regular">Regular</option>
                        <option value="New">Nuevo</option>
                        <option value="Inactive">Inactivo</option>
                    </select>

                    <select
                        value={sortBy}
                        onChange={(e) => setSortBy(e.target.value as any)}
                    >
                        <option value="name">Ordenar por nombre</option>
                        <option value="spent">Ordenar por total gastado</option>
                        <option value="appointments">Ordenar por citas</option>
                        <option value="lastVisit">Ordenar por última visita</option>
                    </select>

                    <button
                        className="sort-order-btn"
                        onClick={() => setSortOrder(sortOrder === 'asc' ? 'desc' : 'asc')}
                    >
                        {sortOrder === 'asc' ? '↑' : '↓'}
                    </button>
                </div>
            </div>

            {/* Lista de Clientes */}
            <div className="customers-list">
                <div className="list-header">
                    <h3>Clientes ({filteredCustomers.length})</h3>
                </div>

                <div className="customers-grid">
                    {filteredCustomers.map(customer => (
                        <div 
                            key={customer.id} 
                            className="customer-card"
                            onClick={() => openCustomerModal(customer)}
                        >
                            <div className="customer-header">
                                <h4>{customer.firstName} {customer.lastName}</h4>
                                <span 
                                    className="segment-badge"
                                    style={{ backgroundColor: getSegmentColor(customer.customerSegment) }}
                                >
                                    {customer.customerSegment}
                                </span>
                            </div>

                            <div className="customer-stats">
                                <div className="stat">
                                    <span className="label">Total gastado:</span>
                                    <span className="value">{formatCurrency(customer.totalSpent)}</span>
                                </div>
                                <div className="stat">
                                    <span className="label">Citas:</span>
                                    <span className="value">{customer.appointmentCount}</span>
                                </div>
                                {customer.lastAppointmentDate && (
                                    <div className="stat">
                                        <span className="label">Última visita:</span>
                                        <span className="value">{formatDate(customer.lastAppointmentDate)}</span>
                                    </div>
                                )}
                            </div>

                            {customer.phone && (
                                <div className="customer-contact">
                                    <span className="phone">{customer.phone}</span>
                                </div>
                            )}

                            {customer.tags && (
                                <div className="customer-tags">
                                    {customer.tags.split(',').map((tag, index) => (
                                        <span key={index} className="tag">{tag.trim()}</span>
                                    ))}
                                </div>
                            )}
                        </div>
                    ))}
                </div>

                {filteredCustomers.length === 0 && (
                    <div className="empty-state">
                        <p>No se encontraron clientes con los filtros aplicados</p>
                    </div>
                )}
            </div>

            {/* Modal de Detalles del Cliente */}
            {showCustomerModal && selectedCustomer && (
                <div className="modal-overlay" onClick={closeCustomerModal}>
                    <div className="customer-modal" onClick={(e) => e.stopPropagation()}>
                        <div className="modal-header">
                            <h3>{selectedCustomer.firstName} {selectedCustomer.lastName}</h3>
                            <button className="close-btn" onClick={closeCustomerModal}>×</button>
                        </div>

                        <div className="modal-content">
                            <div className="customer-details">
                                <div className="detail-section">
                                    <h4>Información Personal</h4>
                                    {selectedCustomer.phone && (
                                        <p><strong>Teléfono:</strong> {selectedCustomer.phone}</p>
                                    )}
                                    {selectedCustomer.dateOfBirth && (
                                        <p><strong>Fecha de nacimiento:</strong> {formatDate(selectedCustomer.dateOfBirth)}</p>
                                    )}
                                    <p><strong>Segmento:</strong> {selectedCustomer.customerSegment}</p>
                                    <p><strong>Cliente desde:</strong> {formatDate(selectedCustomer.createdAt)}</p>
                                </div>

                                <div className="detail-section">
                                    <h4>Estadísticas</h4>
                                    <p><strong>Total gastado:</strong> {formatCurrency(selectedCustomer.totalSpent)}</p>
                                    <p><strong>Número de citas:</strong> {selectedCustomer.appointmentCount}</p>
                                    {selectedCustomer.averageRating && (
                                        <p><strong>Calificación promedio:</strong> {selectedCustomer.averageRating.toFixed(1)}/5</p>
                                    )}
                                    {selectedCustomer.lastAppointmentDate && (
                                        <p><strong>Última cita:</strong> {formatDate(selectedCustomer.lastAppointmentDate)}</p>
                                    )}
                                </div>

                                {selectedCustomer.notes && (
                                    <div className="detail-section">
                                        <h4>Notas</h4>
                                        <p>{selectedCustomer.notes}</p>
                                    </div>
                                )}

                                {selectedCustomer.preferredServiceTypes && (
                                    <div className="detail-section">
                                        <h4>Servicios Preferidos</h4>
                                        <p>{selectedCustomer.preferredServiceTypes}</p>
                                    </div>
                                )}

                                {selectedCustomer.tags && (
                                    <div className="detail-section">
                                        <h4>Etiquetas</h4>
                                        <div className="tags-list">
                                            {selectedCustomer.tags.split(',').map((tag, index) => (
                                                <span key={index} className="tag">{tag.trim()}</span>
                                            ))}
                                        </div>
                                    </div>
                                )}
                            </div>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default CustomerManager;
