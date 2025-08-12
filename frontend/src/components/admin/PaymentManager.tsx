import React, { useState, useEffect } from 'react';
import { Payment, Invoice, BusinessProfile } from '../../types';
import { paymentService } from '../../services/paymentService';
import { businessProfileService } from '../../services/businessProfileService';
import './PaymentManager.css';

interface PaymentManagerProps {
    businessProfile?: BusinessProfile;
}

interface PaymentStats {
    totalRevenue: number;
    monthlyRevenue: number;
    pendingPayments: number;
    completedPayments: number;
    averagePayment: number;
}

const PaymentManager: React.FC<PaymentManagerProps> = ({ businessProfile }) => {
    const [activeTab, setActiveTab] = useState<'payments' | 'invoices' | 'stats'>('payments');
    const [payments, setPayments] = useState<Payment[]>([]);
    const [invoices, setInvoices] = useState<Invoice[]>([]);
    const [stats, setStats] = useState<PaymentStats>({
        totalRevenue: 0,
        monthlyRevenue: 0,
        pendingPayments: 0,
        completedPayments: 0,
        averagePayment: 0
    });
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [selectedPayment, setSelectedPayment] = useState<Payment | null>(null);
    const [showInvoiceModal, setShowInvoiceModal] = useState(false);
    const [invoiceData, setInvoiceData] = useState({
        customerId: '',
        items: [{ description: '', quantity: 1, unitPrice: 0 }],
        dueDate: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0]
    });

    useEffect(() => {
        if (businessProfile?.id) {
            loadPayments();
            loadInvoices();
            loadStats();
        }
    }, [businessProfile?.id]);

    const loadPayments = async () => {
        if (!businessProfile?.id) return;
        setLoading(true);
        try {
            const paymentsData = await paymentService.getPaymentsByBusiness(businessProfile.id);
            setPayments(paymentsData);
        } catch (err) {
            setError('Error loading payments');
            console.error('Error loading payments:', err);
        } finally {
            setLoading(false);
        }
    };

    const loadInvoices = async () => {
        if (!businessProfile?.id) return;
        try {
            const invoicesData = await paymentService.getInvoicesByBusiness(businessProfile.id);
            setInvoices(invoicesData);
        } catch (err) {
            console.error('Error loading invoices:', err);
        }
    };

    const loadStats = async () => {
        if (!businessProfile?.id) return;
        try {
            const statsData = await paymentService.getPaymentStats(businessProfile.id);
            setStats(statsData);
        } catch (err) {
            console.error('Error loading payment stats:', err);
        }
    };

    const handleRefundPayment = async (paymentId: string) => {
        if (!window.confirm('¿Está seguro de que desea procesar el reembolso?')) return;
        
        try {
            await paymentService.refundPayment(paymentId);
            await loadPayments();
            setSelectedPayment(null);
        } catch (err) {
            setError('Error processing refund');
            console.error('Error processing refund:', err);
        }
    };

    const handleCreateInvoice = async (e: React.FormEvent) => {
        e.preventDefault();
        if (!businessProfile?.id) return;

        try {
            const invoiceToCreate = {
                businessId: businessProfile.id,
                customerId: invoiceData.customerId,
                items: invoiceData.items,
                dueDate: invoiceData.dueDate,
                total: invoiceData.items.reduce((sum, item) => sum + (item.quantity * item.unitPrice), 0)
            };

            await paymentService.createInvoice(invoiceToCreate);
            await loadInvoices();
            setShowInvoiceModal(false);
            setInvoiceData({
                customerId: '',
                items: [{ description: '', quantity: 1, unitPrice: 0 }],
                dueDate: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0]
            });
        } catch (err) {
            setError('Error creating invoice');
            console.error('Error creating invoice:', err);
        }
    };

    const addInvoiceItem = () => {
        setInvoiceData({
            ...invoiceData,
            items: [...invoiceData.items, { description: '', quantity: 1, unitPrice: 0 }]
        });
    };

    const removeInvoiceItem = (index: number) => {
        setInvoiceData({
            ...invoiceData,
            items: invoiceData.items.filter((_, i) => i !== index)
        });
    };

    const updateInvoiceItem = (index: number, field: string, value: any) => {
        const newItems = [...invoiceData.items];
        newItems[index] = { ...newItems[index], [field]: value };
        setInvoiceData({ ...invoiceData, items: newItems });
    };

    const formatCurrency = (amount: number) => {
        return new Intl.NumberFormat('es-ES', {
            style: 'currency',
            currency: businessProfile?.currency || 'EUR'
        }).format(amount);
    };

    const getPaymentStatusColor = (status: string) => {
        switch (status) {
            case 'completed': return '#16a34a';
            case 'pending': return '#f59e0b';
            case 'failed': return '#dc2626';
            case 'refunded': return '#6b7280';
            default: return '#6b7280';
        }
    };

    const getPaymentStatusText = (status: string) => {
        switch (status) {
            case 'completed': return 'Completado';
            case 'pending': return 'Pendiente';
            case 'failed': return 'Fallido';
            case 'refunded': return 'Reembolsado';
            default: return status;
        }
    };

    if (!businessProfile) {
        return (
            <div className="payment-manager">
                <div className="no-profile-message">
                    <h3>Configure su perfil de negocio</h3>
                    <p>Debe configurar su perfil de negocio antes de gestionar pagos</p>
                </div>
            </div>
        );
    }

    return (
        <div className="payment-manager">
            <div className="payment-header">
                <h2>Gestión de Pagos</h2>
                <button 
                    className="btn btn-primary"
                    onClick={() => setShowInvoiceModal(true)}
                >
                    <span className="btn-icon">📄</span>
                    Nueva Factura
                </button>
            </div>

            {error && (
                <div className="alert alert-error">
                    {error}
                </div>
            )}

            <div className="payment-tabs">
                <button 
                    className={`tab-btn ${activeTab === 'stats' ? 'active' : ''}`}
                    onClick={() => setActiveTab('stats')}
                >
                    <span className="tab-icon">📊</span>
                    Estadísticas
                </button>
                <button 
                    className={`tab-btn ${activeTab === 'payments' ? 'active' : ''}`}
                    onClick={() => setActiveTab('payments')}
                >
                    <span className="tab-icon">💳</span>
                    Pagos ({payments.length})
                </button>
                <button 
                    className={`tab-btn ${activeTab === 'invoices' ? 'active' : ''}`}
                    onClick={() => setActiveTab('invoices')}
                >
                    <span className="tab-icon">📄</span>
                    Facturas ({invoices.length})
                </button>
            </div>

            <div className="tab-content">
                {activeTab === 'stats' && (
                    <div className="stats-grid">
                        <div className="stat-card">
                            <div className="stat-icon">💰</div>
                            <div className="stat-info">
                                <div className="stat-label">Ingresos Totales</div>
                                <div className="stat-value">{formatCurrency(stats.totalRevenue)}</div>
                            </div>
                        </div>
                        <div className="stat-card">
                            <div className="stat-icon">📅</div>
                            <div className="stat-info">
                                <div className="stat-label">Ingresos del Mes</div>
                                <div className="stat-value">{formatCurrency(stats.monthlyRevenue)}</div>
                            </div>
                        </div>
                        <div className="stat-card">
                            <div className="stat-icon">⏳</div>
                            <div className="stat-info">
                                <div className="stat-label">Pagos Pendientes</div>
                                <div className="stat-value">{stats.pendingPayments}</div>
                            </div>
                        </div>
                        <div className="stat-card">
                            <div className="stat-icon">✅</div>
                            <div className="stat-info">
                                <div className="stat-label">Pagos Completados</div>
                                <div className="stat-value">{stats.completedPayments}</div>
                            </div>
                        </div>
                        <div className="stat-card">
                            <div className="stat-icon">📈</div>
                            <div className="stat-info">
                                <div className="stat-label">Pago Promedio</div>
                                <div className="stat-value">{formatCurrency(stats.averagePayment)}</div>
                            </div>
                        </div>
                    </div>
                )}

                {activeTab === 'payments' && (
                    <div className="payments-section">
                        {loading ? (
                            <div className="loading-container">
                                <div className="spinner"></div>
                                <p>Cargando pagos...</p>
                            </div>
                        ) : payments.length === 0 ? (
                            <div className="empty-state">
                                <div className="empty-icon">💳</div>
                                <h3>No hay pagos registrados</h3>
                                <p>Los pagos aparecerán aquí cuando los clientes realicen reservas</p>
                            </div>
                        ) : (
                            <div className="payments-grid">
                                {payments.map(payment => (
                                    <div key={payment.id} className="payment-card">
                                        <div className="payment-header">
                                            <div className="payment-id">#{payment.id?.slice(-8)}</div>
                                            <div 
                                                className="payment-status"
                                                style={{ backgroundColor: getPaymentStatusColor(payment.status) }}
                                            >
                                                {getPaymentStatusText(payment.status)}
                                            </div>
                                        </div>
                                        <div className="payment-amount">
                                            {formatCurrency(payment.amount)}
                                        </div>
                                        <div className="payment-details">
                                            <div className="payment-method">
                                                <span className="method-icon">
                                                    {payment.paymentMethod === 'credit_card' ? '💳' :
                                                     payment.paymentMethod === 'debit_card' ? '💴' :
                                                     payment.paymentMethod === 'bank_transfer' ? '🏦' : '💰'}
                                                </span>
                                                {payment.paymentMethod}
                                            </div>
                                            <div className="payment-date">
                                                {new Date(payment.createdAt || '').toLocaleDateString()}
                                            </div>
                                        </div>
                                        <div className="payment-actions">
                                            <button 
                                                className="btn btn-secondary btn-sm"
                                                onClick={() => setSelectedPayment(payment)}
                                            >
                                                Ver Detalles
                                            </button>
                                            {payment.status === 'completed' && (
                                                <button 
                                                    className="btn btn-danger btn-sm"
                                                    onClick={() => handleRefundPayment(payment.id!)}
                                                >
                                                    Reembolsar
                                                </button>
                                            )}
                                        </div>
                                    </div>
                                ))}
                            </div>
                        )}
                    </div>
                )}

                {activeTab === 'invoices' && (
                    <div className="invoices-section">
                        {invoices.length === 0 ? (
                            <div className="empty-state">
                                <div className="empty-icon">📄</div>
                                <h3>No hay facturas creadas</h3>
                                <p>Cree facturas para gestionar pagos de servicios personalizados</p>
                            </div>
                        ) : (
                            <div className="invoices-grid">
                                {invoices.map(invoice => (
                                    <div key={invoice.id} className="invoice-card">
                                        <div className="invoice-header">
                                            <div className="invoice-number">#{invoice.invoiceNumber}</div>
                                            <div 
                                                className="invoice-status"
                                                style={{ backgroundColor: getPaymentStatusColor(invoice.status) }}
                                            >
                                                {getPaymentStatusText(invoice.status)}
                                            </div>
                                        </div>
                                        <div className="invoice-amount">
                                            {formatCurrency(invoice.total)}
                                        </div>
                                        <div className="invoice-dates">
                                            <div>Creada: {new Date(invoice.createdAt || '').toLocaleDateString()}</div>
                                            <div>Vence: {new Date(invoice.dueDate).toLocaleDateString()}</div>
                                        </div>
                                        <div className="invoice-actions">
                                            <button className="btn btn-secondary btn-sm">
                                                Ver PDF
                                            </button>
                                            <button className="btn btn-primary btn-sm">
                                                Enviar
                                            </button>
                                        </div>
                                    </div>
                                ))}
                            </div>
                        )}
                    </div>
                )}
            </div>

            {/* Payment Details Modal */}
            {selectedPayment && (
                <div className="modal-overlay" onClick={() => setSelectedPayment(null)}>
                    <div className="modal-content" onClick={e => e.stopPropagation()}>
                        <div className="modal-header">
                            <h3>Detalles del Pago #{selectedPayment.id?.slice(-8)}</h3>
                            <button 
                                className="modal-close"
                                onClick={() => setSelectedPayment(null)}
                            >
                                ×
                            </button>
                        </div>
                        <div className="modal-body">
                            <div className="payment-detail-grid">
                                <div className="detail-item">
                                    <label>Monto:</label>
                                    <span>{formatCurrency(selectedPayment.amount)}</span>
                                </div>
                                <div className="detail-item">
                                    <label>Estado:</label>
                                    <span 
                                        className="status-badge"
                                        style={{ backgroundColor: getPaymentStatusColor(selectedPayment.status) }}
                                    >
                                        {getPaymentStatusText(selectedPayment.status)}
                                    </span>
                                </div>
                                <div className="detail-item">
                                    <label>Método:</label>
                                    <span>{selectedPayment.paymentMethod}</span>
                                </div>
                                <div className="detail-item">
                                    <label>Fecha:</label>
                                    <span>{new Date(selectedPayment.createdAt || '').toLocaleString()}</span>
                                </div>
                                {selectedPayment.description && (
                                    <div className="detail-item full-width">
                                        <label>Descripción:</label>
                                        <span>{selectedPayment.description}</span>
                                    </div>
                                )}
                                {selectedPayment.metadata && (
                                    <div className="detail-item full-width">
                                        <label>Información Adicional:</label>
                                        <pre>{JSON.stringify(selectedPayment.metadata, null, 2)}</pre>
                                    </div>
                                )}
                            </div>
                        </div>
                    </div>
                </div>
            )}

            {/* Create Invoice Modal */}
            {showInvoiceModal && (
                <div className="modal-overlay" onClick={() => setShowInvoiceModal(false)}>
                    <div className="modal-content large" onClick={e => e.stopPropagation()}>
                        <div className="modal-header">
                            <h3>Nueva Factura</h3>
                            <button 
                                className="modal-close"
                                onClick={() => setShowInvoiceModal(false)}
                            >
                                ×
                            </button>
                        </div>
                        <form onSubmit={handleCreateInvoice} className="modal-body">
                            <div className="form-group">
                                <label>ID del Cliente:</label>
                                <input
                                    type="text"
                                    value={invoiceData.customerId}
                                    onChange={e => setInvoiceData({...invoiceData, customerId: e.target.value})}
                                    required
                                />
                            </div>
                            
                            <div className="form-group">
                                <label>Fecha de Vencimiento:</label>
                                <input
                                    type="date"
                                    value={invoiceData.dueDate}
                                    onChange={e => setInvoiceData({...invoiceData, dueDate: e.target.value})}
                                    required
                                />
                            </div>

                            <div className="invoice-items">
                                <div className="items-header">
                                    <h4>Items de la Factura</h4>
                                    <button 
                                        type="button"
                                        className="btn btn-secondary btn-sm"
                                        onClick={addInvoiceItem}
                                    >
                                        + Agregar Item
                                    </button>
                                </div>
                                
                                {invoiceData.items.map((item, index) => (
                                    <div key={index} className="invoice-item">
                                        <input
                                            type="text"
                                            placeholder="Descripción"
                                            value={item.description}
                                            onChange={e => updateInvoiceItem(index, 'description', e.target.value)}
                                            required
                                        />
                                        <input
                                            type="number"
                                            placeholder="Cantidad"
                                            value={item.quantity}
                                            onChange={e => updateInvoiceItem(index, 'quantity', parseInt(e.target.value))}
                                            min="1"
                                            required
                                        />
                                        <input
                                            type="number"
                                            placeholder="Precio Unitario"
                                            value={item.unitPrice}
                                            onChange={e => updateInvoiceItem(index, 'unitPrice', parseFloat(e.target.value))}
                                            step="0.01"
                                            min="0"
                                            required
                                        />
                                        <span className="item-total">
                                            {formatCurrency(item.quantity * item.unitPrice)}
                                        </span>
                                        {invoiceData.items.length > 1 && (
                                            <button 
                                                type="button"
                                                className="btn btn-danger btn-sm"
                                                onClick={() => removeInvoiceItem(index)}
                                            >
                                                ×
                                            </button>
                                        )}
                                    </div>
                                ))}
                            </div>

                            <div className="invoice-total">
                                <strong>
                                    Total: {formatCurrency(
                                        invoiceData.items.reduce((sum, item) => sum + (item.quantity * item.unitPrice), 0)
                                    )}
                                </strong>
                            </div>

                            <div className="modal-actions">
                                <button type="button" className="btn btn-secondary" onClick={() => setShowInvoiceModal(false)}>
                                    Cancelar
                                </button>
                                <button type="submit" className="btn btn-primary">
                                    Crear Factura
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </div>
    );
};

export default PaymentManager;
