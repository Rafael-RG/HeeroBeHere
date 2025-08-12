import React, { useState, useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import './RegisterPage.css';

const RegisterPage: React.FC = () => {
  const [formData, setFormData] = useState({
    username: '',
    email: '',
    password: '',
    confirmPassword: ''
  });
  const [loading, setLoading] = useState(false);
  const [userType, setUserType] = useState<'customer' | 'admin'>('customer');
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();

  useEffect(() => {
    const type = searchParams.get('type');
    if (type === 'admin' || type === 'customer') {
      setUserType(type);
    }
  }, [searchParams]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (formData.password !== formData.confirmPassword) {
      alert('Las contraseñas no coinciden');
      return;
    }

    if (formData.password.length < 6) {
      alert('La contraseña debe tener al menos 6 caracteres');
      return;
    }

    setLoading(true);

    try {
      const endpoint = userType === 'admin' 
        ? '/api/auth/register-admin'
        : '/api/auth/register';

      const response = await fetch(endpoint, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          username: formData.username,
          email: formData.email,
          password: formData.password
        }),
      });

      if (response.ok) {
        alert(`¡Registro exitoso como ${userType === 'admin' ? 'administrador' : 'cliente'}! Ahora puedes iniciar sesión`);
        navigate(`/login?type=${userType}`);
      } else {
        const error = await response.text();
        alert(`Error en el registro: ${error}`);
      }
    } catch (error) {
      console.error('Error:', error);
      alert('Error de conexión');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="register-page">
      <div className="register-container">
        <div className="register-form">
          <h2>
            Crear Cuenta - {userType === 'admin' ? 'Administrador' : 'Cliente'}
          </h2>
          
          <div className="user-type-selector">
            <button
              type="button"
              className={`type-btn ${userType === 'customer' ? 'active' : ''}`}
              onClick={() => setUserType('customer')}
            >
              Cliente
            </button>
            <button
              type="button"
              className={`type-btn ${userType === 'admin' ? 'active' : ''}`}
              onClick={() => setUserType('admin')}
            >
              Administrador
            </button>
          </div>

          <div className="register-info">
            {userType === 'customer' ? (
              <p className="info-text">
                🎉 ¡Comienza tu trial gratuito de 7 días! Reserva citas y disfruta de nuestros servicios.
              </p>
            ) : (
              <p className="info-text">
                🚀 ¡Gestiona tu negocio! Crea servicios, administra citas y haz crecer tu empresa.
              </p>
            )}
          </div>

          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label htmlFor="username">Nombre de usuario:</label>
              <input
                type="text"
                id="username"
                name="username"
                value={formData.username}
                onChange={handleChange}
                required
                placeholder={`Nombre de usuario ${userType === 'admin' ? 'del administrador' : 'del cliente'}`}
              />
            </div>
            <div className="form-group">
              <label htmlFor="email">Email:</label>
              <input
                type="email"
                id="email"
                name="email"
                value={formData.email}
                onChange={handleChange}
                required
                placeholder="tu@email.com"
              />
            </div>
            <div className="form-group">
              <label htmlFor="password">Contraseña:</label>
              <input
                type="password"
                id="password"
                name="password"
                value={formData.password}
                onChange={handleChange}
                required
                placeholder="Mínimo 6 caracteres"
                minLength={6}
              />
            </div>
            <div className="form-group">
              <label htmlFor="confirmPassword">Confirmar contraseña:</label>
              <input
                type="password"
                id="confirmPassword"
                name="confirmPassword"
                value={formData.confirmPassword}
                onChange={handleChange}
                required
                placeholder="Repite tu contraseña"
              />
            </div>
            
            <div className="features-list">
              <h4>Incluye:</h4>
              <ul>
                {userType === 'customer' ? (
                  <>
                    <li>✅ 7 días de trial gratuito</li>
                    <li>✅ Reserva de citas online</li>
                    <li>✅ Historial de servicios</li>
                    <li>✅ Notificaciones automáticas</li>
                  </>
                ) : (
                  <>
                    <li>✅ Panel de administración completo</li>
                    <li>✅ Gestión de servicios y precios</li>
                    <li>✅ Estadísticas y reportes</li>
                    <li>✅ Gestión de clientes y citas</li>
                  </>
                )}
              </ul>
            </div>

            <button type="submit" disabled={loading} className="btn btn-primary">
              {loading ? 'Registrando...' : `Crear Cuenta ${userType === 'admin' ? 'de Administrador' : 'de Cliente'}`}
            </button>
          </form>
          
          <div className="register-links">
            <p>
              ¿Ya tienes cuenta?{' '}
              <a href={`/login?type=${userType}`}>
                Inicia sesión como {userType === 'admin' ? 'administrador' : 'cliente'}
              </a>
            </p>
            <p>
              <a href="/">Volver al inicio</a>
            </p>
          </div>
        </div>
      </div>
    </div>
  );
};

export default RegisterPage;
