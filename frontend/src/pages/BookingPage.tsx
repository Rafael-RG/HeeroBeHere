import React, { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';
import { useUser } from '../contexts/UserContext';
import './BookingPage.css';

interface Service {
  id: string;
  name: string;
  description: string;
  price: number;
  duration: number;
  isActive: boolean;
  category: string;
  serviceType: string;
}

interface TimeSlot {
  time: string;
  available: boolean;
}

interface User {
  id: string;
  username: string;
  email: string;
  isAdmin: boolean;
}

const BookingPage: React.FC = () => {
  const { adminId } = useParams<{ adminId: string }>();
  const { user, setUser, checkSession } = useUser();
  const [currentStep, setCurrentStep] = useState(1);
  const [services, setServices] = useState<Service[]>([]);
  const [servicesByCategory, setServicesByCategory] = useState<{ [key: string]: Service[] }>({});
  const [filteredServicesByCategory, setFilteredServicesByCategory] = useState<{ [key: string]: Service[] }>({});
  const [selectedService, setSelectedService] = useState<Service | null>(null);
  const [selectedDate, setSelectedDate] = useState<string>('');
  const [availableSlots, setAvailableSlots] = useState<Date[]>([]);
  const [selectedSlot, setSelectedSlot] = useState<Date | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>('');
  const [showLoginForm, setShowLoginForm] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedCategory, setSelectedCategory] = useState('all');
  const [selectedServiceType, setSelectedServiceType] = useState('all');
  const [collapsedCategories, setCollapsedCategories] = useState<{ [key: string]: boolean }>({});
  const [bookingForm, setBookingForm] = useState({
    email: '',
    username: '',
    password: '',
    notes: ''
  });

  // Cargar servicios del administrador
  useEffect(() => {
    loadServices();
    // El contexto UserProvider ya maneja la verificación de sesión
  }, [adminId]);

  // Detectar cambios en el estado del usuario y forzar actualización
  useEffect(() => {
    console.log('🔄 Estado de usuario cambió:', user ? `Usuario ${user.username} conectado` : 'Usuario desconectado');
    // Cuando el usuario se loguea, cerrar automáticamente el formulario
    if (user && showLoginForm) {
      console.log('✅ Usuario logueado, cerrando formulario automáticamente');
      setShowLoginForm(false);
    }
  }, [user, showLoginForm]);

  // Aplicar filtros cuando cambian los términos de búsqueda o filtros
  useEffect(() => {
    applyFilters();
  }, [servicesByCategory, searchTerm, selectedCategory, selectedServiceType]);

  // Cargar slots disponibles cuando se selecciona un servicio y fecha
  useEffect(() => {
    if (selectedService && selectedDate) {
      loadAvailableSlots();
    }
  }, [selectedService, selectedDate]);

  // Debug: Observar cambios en availableSlots
  useEffect(() => {
    console.log('useEffect: availableSlots cambió:', availableSlots);
  }, [availableSlots]);

  // Función para aplicar filtros
  const applyFilters = () => {
    let filteredServices = { ...servicesByCategory };

    // Filtrar por categoría
    if (selectedCategory !== 'all') {
      filteredServices = {
        [selectedCategory]: filteredServices[selectedCategory] || []
      };
    }

    // Aplicar filtros de búsqueda y tipo de servicio
    Object.keys(filteredServices).forEach(category => {
      filteredServices[category] = filteredServices[category].filter(service => {
        const matchesSearch = searchTerm === '' || 
          service.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
          service.description.toLowerCase().includes(searchTerm.toLowerCase());
        
        const matchesServiceType = selectedServiceType === 'all' || 
          service.serviceType === selectedServiceType;

        return matchesSearch && matchesServiceType;
      });

      // Eliminar categorías vacías
      if (filteredServices[category].length === 0) {
        delete filteredServices[category];
      }
    });

    setFilteredServicesByCategory(filteredServices);
  };

  // Función para colapsar/expandir categorías
  const toggleCategoryCollapse = (category: string) => {
    setCollapsedCategories(prev => ({
      ...prev,
      [category]: !prev[category]
    }));
  };

  // Obtener todas las categorías únicas
  const getAllCategories = () => {
    return Object.keys(servicesByCategory);
  };

  // Obtener todos los tipos de servicio únicos
  const getAllServiceTypes = () => {
    const types = new Set<string>();
    services.forEach(service => {
      if (service.serviceType) {
        types.add(service.serviceType);
      }
    });
    return Array.from(types);
  };

  // Verificar si hay una sesión de usuario activa
  const loadServices = async () => {
    try {
      setLoading(true);
      console.log('Loading services...'); // Debug
      const response = await fetch('http://localhost:7071/api/GetAllServices');
      console.log('Response status:', response.status); // Debug
      if (response.ok) {
        const allServices = await response.json();
        console.log('All services received:', allServices); // Debug
        
        // Si hay adminId específico, filtrar solo servicios de ese admin
        // Si no hay adminId, mostrar todos los servicios activos
        let servicesToShow;
        if (adminId) {
          servicesToShow = allServices.filter((service: any) => 
            service.createdByUserId === adminId && service.isActive
          );
        } else {
          // Mostrar todos los servicios activos
          servicesToShow = allServices.filter((service: any) => service.isActive);
        }
        
        console.log('Services to show:', servicesToShow); // Debug
        setServices(servicesToShow);
        
        // Agrupar servicios por categoría
        const grouped = servicesToShow.reduce((acc: { [key: string]: Service[] }, service: Service) => {
          const category = service.category || 'Sin Categoría';
          if (!acc[category]) {
            acc[category] = [];
          }
          acc[category].push(service);
          return acc;
        }, {});
        
        console.log('Services grouped by category:', grouped); // Debug
        setServicesByCategory(grouped);
      } else {
        const errorText = await response.text();
        console.error('Error response:', errorText);
        setError('Error al cargar los servicios: ' + errorText);
      }
    } catch (error) {
      console.error('Error loading services:', error);
      setError('Error al cargar los servicios');
    } finally {
      setLoading(false);
    }
  };

  const loadAvailableSlots = async () => {
    console.log('🔄 loadAvailableSlots llamada con:', { selectedService, selectedDate });
    
    if (!selectedService || !selectedDate) {
      console.log('❌ Saliendo: selectedService o selectedDate faltante');
      return;
    }

    try {
      setLoading(true);
      setError(''); // Limpiar errores previos
      
      const url = `http://localhost:7071/api/GetAvailableSlots?serviceId=${selectedService.id}&date=${selectedDate}`;
      console.log('📡 Haciendo llamada a:', url);
      
      const response = await fetch(url);
      console.log('📥 Respuesta recibida:', response.status, response.statusText);
      
      if (response.ok) {
        const slots = await response.json();
        console.log('✅ Horarios recibidos del backend:', slots);
        console.log('📊 Tipo de datos recibidos:', typeof slots, 'Es array:', Array.isArray(slots));
        
        if (Array.isArray(slots) && slots.length > 0) {
          const mappedSlots = slots.map((slot: string) => {
            console.log('🔄 Procesando slot:', slot);
            return new Date(slot);
          });
          console.log('✅ Horarios mapeados:', mappedSlots);
          setAvailableSlots(mappedSlots);
          console.log('💾 setAvailableSlots ejecutado con:', mappedSlots.length, 'horarios');
        } else {
          console.log('⚠️ Array vacío o no válido recibido');
          setAvailableSlots([]);
        }
      } else {
        const errorText = await response.text();
        console.error('❌ Error HTTP:', response.status, response.statusText, 'Body:', errorText);
        setError('Error al cargar horarios disponibles');
      }
    } catch (error) {
      console.error('💥 Excepción en loadAvailableSlots:', error);
      setError('Error al cargar horarios disponibles');
    } finally {
      setLoading(false);
      console.log('🏁 loadAvailableSlots terminado');
    }
  };

  const handleLogin = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      setError(''); // Limpiar errores previos
      
      const response = await fetch('http://localhost:7071/api/auth/login', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          email: bookingForm.email,
          password: bookingForm.password
        })
      });

      if (response.ok) {
        const loginData = await response.json();
        console.log('✅ Login exitoso:', loginData);
        
        // Guardar datos del usuario usando el contexto
        const userData = {
          id: loginData.User.Id,
          username: loginData.User.Name,
          email: loginData.User.Email,
          isAdmin: loginData.User.IsAdmin
        };
        
        // Guardar token en localStorage
        localStorage.setItem('userToken', loginData.Token);
        
        // Actualizar el contexto (esto también actualiza localStorage)
        console.log('🔑 Actualizando estado del usuario después del login:', userData);
        setUser(userData);
        
        console.log('✅ Cerrando formulario de login');
        setShowLoginForm(false);
        // Limpiar los campos del formulario de login
        setBookingForm({
          ...bookingForm,
          email: '',
          password: '',
          username: ''
        });
        
        console.log('📦 Datos guardados - Usuario:', userData, 'Token:', loginData.Token.substring(0, 20) + '...');
      } else {
        const errorText = await response.text();
        setError(errorText || 'Credenciales incorrectas');
        console.log('❌ Error en login:', errorText);
      }
    } catch (error) {
      console.error('💥 Error en login:', error);
      setError('Error al iniciar sesión');
    } finally {
      setLoading(false);
    }
  };

  const handleRegister = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      setError(''); // Limpiar errores previos
      
      const response = await fetch('http://localhost:7071/api/auth/register', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          username: bookingForm.username,
          email: bookingForm.email,
          password: bookingForm.password
        })
      });

      if (response.ok) {
        const registerData = await response.json();
        console.log('✅ Registro exitoso:', registerData);
        
        // Después del registro exitoso, hacer login automáticamente
        const loginResponse = await fetch('http://localhost:7071/api/auth/login', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
          },
          body: JSON.stringify({
            email: bookingForm.email,
            password: bookingForm.password
          })
        });

        if (loginResponse.ok) {
          const loginData = await loginResponse.json();
          
          // Guardar datos del usuario usando el contexto
          const userData = {
            id: loginData.User.Id,
            username: loginData.User.Name,
            email: loginData.User.Email,
            isAdmin: loginData.User.IsAdmin
          };
          
          // Guardar token en localStorage
          localStorage.setItem('userToken', loginData.Token);
          
          // Actualizar el contexto (esto también actualiza localStorage)
          console.log('🔑 Actualizando estado del usuario después del login:', userData);
          setUser(userData);
          
          console.log('✅ Cerrando formulario de login');
          setShowLoginForm(false);
          setBookingForm({
            ...bookingForm,
            email: '',
            password: '',
            username: ''
          });
          
          console.log('📦 Auto-login después de registro exitoso');
        }
      } else {
        const errorText = await response.text();
        setError(errorText);
        console.log('❌ Error en registro:', errorText);
      }
    } catch (error) {
      console.error('💥 Error en registro:', error);
      setError('Error al registrarse');
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = () => {
    setUser(null);
    localStorage.removeItem('userSession');
    localStorage.removeItem('userToken');
    setCurrentStep(1);
    setShowLoginForm(false);
    // Resetear el estado del formulario de reserva
    setSelectedService(null);
    setSelectedDate('');
    setSelectedSlot(null);
    setAvailableSlots([]);
    setBookingForm({
      email: '',
      username: '',
      password: '',
      notes: ''
    });
    console.log('🚪 Usuario deslogueado y estado reseteado');
  };

  const handleBookAppointment = async () => {
    if (!user || !selectedService || !selectedSlot) {
      setError('Faltan datos para completar la reserva');
      return;
    }

    try {
      setLoading(true);
      setError(''); // Limpiar errores previos
      
      console.log('📝 Creando cita con datos:', {
        userId: user.id,
        serviceId: selectedService.id,
        serviceName: selectedService.name,
        appointmentDate: selectedSlot.toISOString(),
        notes: bookingForm.notes
      });

      const response = await fetch('http://localhost:7071/api/CreateAppointment', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          userId: user.id,
          serviceId: selectedService.id,
          appointmentDate: selectedSlot.toISOString(),
          notes: bookingForm.notes || ''
        })
      });

      if (response.ok) {
        const appointmentData = await response.json();
        console.log('✅ Cita creada exitosamente:', appointmentData);
        
        // Mostrar mensaje de éxito más detallado
        const successMessage = `¡Cita reservada exitosamente!
        
Detalles de tu reserva:
• Servicio: ${selectedService.name}
• Fecha: ${new Date(selectedDate).toLocaleDateString('es-ES')}
• Hora: ${formatTime(selectedSlot)}
• Precio: ${formatPrice(selectedService.price)}
${bookingForm.notes ? `• Notas: ${bookingForm.notes}` : ''}

¡Te esperamos!`;
        
        alert(successMessage);
        
        // Resetear formulario pero mantener al usuario logueado
        setSelectedService(null);
        setSelectedDate('');
        setSelectedSlot(null);
        setAvailableSlots([]);
        setBookingForm({ ...bookingForm, notes: '' });
        setCurrentStep(1); // Volver al paso 1
        
        console.log('🔄 Formulario reseteado, usuario mantiene sesión');
      } else {
        const errorText = await response.text();
        console.error('❌ Error creando cita:', errorText);
        setError(`Error al crear la cita: ${errorText}`);
      }
    } catch (error) {
      console.error('💥 Excepción creando cita:', error);
      setError('Error al crear la cita. Por favor, inténtalo de nuevo.');
    } finally {
      setLoading(false);
    }
  };

  const formatTime = (date: Date) => {
    return date.toLocaleTimeString('es-ES', { 
      hour: '2-digit', 
      minute: '2-digit' 
    });
  };

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'EUR'
    }).format(price);
  };

  // Obtener fecha mínima (hoy)
  const today = new Date().toISOString().split('T')[0];

  return (
    <div className="booking-page">
      <div className="booking-container">
        <h1>Reservar Cita</h1>
        
        {error && <div className="error-message">{error}</div>}
        {loading && <div className="loading">Cargando...</div>}

        {/* Paso 1: Seleccionar Servicio */}
        <div className="booking-step">
          <h2>1. Selecciona un Servicio</h2>
          
          {/* Filtros de búsqueda */}
          <div className="filters-section">
            <div className="search-filters">
              <div className="filter-group">
                <label htmlFor="search">Buscar servicios:</label>
                <input
                  id="search"
                  type="text"
                  placeholder="Buscar por nombre o descripción..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  className="search-input"
                />
              </div>

              <div className="filter-group">
                <label htmlFor="category-filter">Filtrar por categoría:</label>
                <select
                  id="category-filter"
                  value={selectedCategory}
                  onChange={(e) => setSelectedCategory(e.target.value)}
                  className="filter-select"
                >
                  <option value="all">Todas las categorías</option>
                  {getAllCategories().map(category => (
                    <option key={category} value={category}>{category}</option>
                  ))}
                </select>
              </div>

              <div className="filter-group">
                <label htmlFor="type-filter">Filtrar por tipo:</label>
                <select
                  id="type-filter"
                  value={selectedServiceType}
                  onChange={(e) => setSelectedServiceType(e.target.value)}
                  className="filter-select"
                >
                  <option value="all">Todos los tipos</option>
                  {getAllServiceTypes().map(type => (
                    <option key={type} value={type}>{type}</option>
                  ))}
                </select>
              </div>

              {/* Botón para limpiar filtros */}
              {(searchTerm || selectedCategory !== 'all' || selectedServiceType !== 'all') && (
                <button 
                  className="clear-filters-btn"
                  onClick={() => {
                    setSearchTerm('');
                    setSelectedCategory('all');
                    setSelectedServiceType('all');
                  }}
                >
                  Limpiar Filtros
                </button>
              )}
            </div>
          </div>

          <div className="services-by-category">
            {Object.keys(filteredServicesByCategory).length > 0 ? (
              Object.entries(filteredServicesByCategory).map(([category, categoryServices]) => (
                <div key={category} className="category-section">
                  <div 
                    className="category-header"
                    onClick={() => toggleCategoryCollapse(category)}
                  >
                    <h3 className="category-title">{category}</h3>
                    <span className="category-toggle">
                      {collapsedCategories[category] ? '▶' : '▼'}
                    </span>
                    <span className="category-count">({categoryServices.length})</span>
                  </div>
                  
                  {!collapsedCategories[category] && (
                    <div className="services-grid">
                      {categoryServices.map(service => (
                        <div 
                          key={service.id}
                          className={`service-card ${selectedService?.id === service.id ? 'selected' : ''}`}
                          onClick={() => setSelectedService(service)}
                        >
                          <h4>{service.name}</h4>
                          <p className="service-description">{service.description}</p>
                          <div className="service-details">
                            <span className="price">{formatPrice(service.price)}</span>
                            <span className="duration">{service.duration} min</span>
                          </div>
                          {service.serviceType && (
                            <span className="service-type">{service.serviceType}</span>
                          )}
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              ))
            ) : (
              <div className="no-services">
                <p>No se encontraron servicios con los filtros aplicados</p>
                <button 
                  className="clear-filters-btn"
                  onClick={() => {
                    setSearchTerm('');
                    setSelectedCategory('all');
                    setSelectedServiceType('all');
                  }}
                >
                  Limpiar Filtros
                </button>
              </div>
            )}
          </div>
        </div>

        {/* Paso 2: Seleccionar Fecha */}
        {selectedService && (
          <div className="booking-step">
            <h2>2. Selecciona una Fecha</h2>
            <input
              type="date"
              value={selectedDate}
              min={today}
              onChange={(e) => setSelectedDate(e.target.value)}
              className="date-input"
            />
          </div>
        )}

        {/* Paso 3: Seleccionar Horario */}
        {selectedService && selectedDate && (
          <div className="booking-step">
            <h2>3. Selecciona un Horario</h2>
            <div className="time-slots">
              {(() => {
                console.log('🎨 RENDERIZADO - availableSlots.length:', availableSlots.length);
                console.log('🎨 RENDERIZADO - availableSlots:', availableSlots);
                console.log('🎨 RENDERIZADO - selectedService:', selectedService);
                console.log('🎨 RENDERIZADO - selectedDate:', selectedDate);
                
                if (availableSlots.length > 0) {
                  console.log('✅ Renderizando', availableSlots.length, 'botones de horarios');
                  return availableSlots.map((slot, index) => {
                    console.log('🔘 Renderizando slot', index, ':', slot, 'formatTime:', formatTime(slot));
                    return (
                      <button
                        key={index}
                        className={`time-slot ${selectedSlot?.getTime() === slot.getTime() ? 'selected' : ''}`}
                        onClick={() => {
                          setSelectedSlot(slot);
                          checkSession(); // Verificar sesión al seleccionar horario
                        }}
                      >
                        {formatTime(slot)}
                      </button>
                    );
                  });
                } else {
                  console.log('❌ Mostrando mensaje: No hay horarios disponibles');
                  return <p className="no-slots">No hay horarios disponibles para esta fecha</p>;
                }
              })()}
            </div>
          </div>
        )}

        {/* Paso 4: Login/Registro o Datos adicionales */}
        {selectedService && selectedDate && selectedSlot && (
          <div className="booking-step">
            <h2>4. Completar Reserva</h2>
            
            {!user ? (
              <div className="auth-section">
                <div className="auth-prompt">
                  <h3>🔒 Autenticación Requerida</h3>
                  <p>Para completar tu reserva, necesitas una cuenta. Puedes iniciar sesión si ya tienes una cuenta, o crear una nueva cuenta gratuita.</p>
                </div>
                
                <div className="auth-buttons">
                  <button 
                    className="btn-primary"
                    onClick={() => setShowLoginForm(true)}
                  >
                    {showLoginForm ? 'Ocultar Formulario' : 'Iniciar Sesión / Registrarse'}
                  </button>
                </div>

                {showLoginForm && (
                  <div className="auth-form">
                    <div className="form-header">
                      <h4>Acceso a tu cuenta</h4>
                      <p className="form-instruction">
                        {bookingForm.username ? 
                          '📝 Modo Registro: Completa todos los campos para crear tu cuenta' : 
                          '🔑 Modo Login: Ingresa tu email y contraseña. Para registrarte, agrega un nombre de usuario.'
                        }
                      </p>
                    </div>
                    
                    <form onSubmit={bookingForm.username ? handleRegister : handleLogin}>
                      <div className="form-group">
                        <label htmlFor="auth-email">
                          <span className="label-text">📧 Email:</span>
                          <span className="required">*</span>
                        </label>
                        <input
                          id="auth-email"
                          type="email"
                          value={bookingForm.email}
                          onChange={(e) => setBookingForm({
                            ...bookingForm,
                            email: e.target.value
                          })}
                          placeholder="tu@email.com"
                          required
                        />
                      </div>

                      <div className="form-group">
                        <label htmlFor="auth-username">
                          <span className="label-text">👤 Nombre de Usuario:</span>
                          <span className="optional">(Para registro únicamente)</span>
                        </label>
                        <input
                          id="auth-username"
                          type="text"
                          value={bookingForm.username}
                          onChange={(e) => setBookingForm({
                            ...bookingForm,
                            username: e.target.value
                          })}
                          placeholder="Deja vacío si ya tienes cuenta"
                        />
                        <small className="field-help">
                          Si agregas un nombre de usuario, se creará una cuenta nueva. Si lo dejas vacío, se intentará iniciar sesión.
                        </small>
                      </div>

                      <div className="form-group">
                        <label htmlFor="auth-password">
                          <span className="label-text">🔒 Contraseña:</span>
                          <span className="required">*</span>
                        </label>
                        <input
                          id="auth-password"
                          type="password"
                          value={bookingForm.password}
                          onChange={(e) => setBookingForm({
                            ...bookingForm,
                            password: e.target.value
                          })}
                          placeholder="Tu contraseña"
                          required
                        />
                      </div>

                      <button 
                        type="submit" 
                        className="btn-submit"
                        disabled={loading}
                      >
                        {loading ? '⏳ Procesando...' : 
                         (bookingForm.username ? '📝 Crear Cuenta y Continuar' : '🔑 Iniciar Sesión')}
                      </button>
                    </form>
                    
                    <div className="quick-access">
                      <p className="quick-access-title">🚀 Acceso rápido para pruebas:</p>
                      <button 
                        type="button"
                        className="btn-demo"
                        onClick={() => setBookingForm({
                          ...bookingForm,
                          email: 'cliente@test.com',
                          password: 'cliente123',
                          username: ''
                        })}
                      >
                        Usar cuenta demo de cliente
                      </button>
                    </div>
                  </div>
                )}
              </div>
            ) : (
              <div className="booking-summary">
                <div className="user-session-info">
                  <div className="session-header">
                    <h3>✅ Sesión Activa</h3>
                    <button 
                      className="logout-btn"
                      onClick={handleLogout}
                      title="Cerrar sesión"
                    >
                      🚪 Cerrar Sesión
                    </button>
                  </div>
                  <p className="logged-user">
                    Conectado como: <strong>{user.username}</strong> 
                    <span className="user-email">({user.email})</span>
                  </p>
                </div>

                <div className="reservation-summary">
                  <h3>📋 Resumen de tu Reserva</h3>
                  <div className="summary-grid">
                    <div className="summary-item">
                      <span className="summary-label">👤 Cliente:</span>
                      <span className="summary-value">{user.username}</span>
                    </div>
                    <div className="summary-item">
                      <span className="summary-label">🛠️ Servicio:</span>
                      <span className="summary-value">{selectedService.name}</span>
                    </div>
                    <div className="summary-item">
                      <span className="summary-label">📅 Fecha:</span>
                      <span className="summary-value">{new Date(selectedDate).toLocaleDateString('es-ES', { 
                        weekday: 'long', 
                        year: 'numeric', 
                        month: 'long', 
                        day: 'numeric' 
                      })}</span>
                    </div>
                    <div className="summary-item">
                      <span className="summary-label">⏰ Hora:</span>
                      <span className="summary-value">{formatTime(selectedSlot)}</span>
                    </div>
                    <div className="summary-item">
                      <span className="summary-label">⏱️ Duración:</span>
                      <span className="summary-value">{selectedService.duration} minutos</span>
                    </div>
                    <div className="summary-item total-price">
                      <span className="summary-label">💰 Precio Total:</span>
                      <span className="summary-value price-highlight">{formatPrice(selectedService.price)}</span>
                    </div>
                  </div>
                </div>

                <div className="additional-notes">
                  <label htmlFor="booking-notes">
                    <span className="label-text">📝 Notas adicionales:</span>
                    <span className="optional">(Opcional)</span>
                  </label>
                  <textarea
                    id="booking-notes"
                    value={bookingForm.notes}
                    onChange={(e) => setBookingForm({
                      ...bookingForm,
                      notes: e.target.value
                    })}
                    placeholder="¿Alguna información especial que debamos saber? (alergias, preferencias, instrucciones especiales, etc.)"
                    rows={4}
                  />
                </div>

                <div className="final-actions">
                  <button 
                    className="book-button"
                    onClick={handleBookAppointment}
                    disabled={loading}
                  >
                    {loading ? '⏳ Creando Reserva...' : '🎯 Confirmar Reserva'}
                  </button>
                  
                  <p className="confirmation-text">
                    Al confirmar, se creará tu cita y recibirás los detalles de confirmación.
                  </p>
                </div>
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
};

export default BookingPage;
