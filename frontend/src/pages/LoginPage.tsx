import React, { useState, useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { useUser } from '../contexts/UserContext';
import './LoginPage.css';

const LoginPage: React.FC = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [userType, setUserType] = useState<'customer' | 'admin'>('customer');
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const { setUser } = useUser();

  useEffect(() => {
    const type = searchParams.get('type');
    if (type === 'admin' || type === 'customer') {
      setUserType(type);
    }
  }, [searchParams]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);

    try {
      const response = await fetch('http://localhost:7071/api/auth/login', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ email, password }),
      });

      if (response.ok) {
        const data = await response.json();
        console.log('Login response:', data); // Para debug
        
        // Verificar que el tipo de usuario coincide con lo esperado
        if (userType === 'admin' && !data.User.IsAdmin) {
          alert('Esta cuenta no tiene permisos de administrador');
          setLoading(false);
          return;
        }
        
        if (userType === 'customer' && data.User.IsAdmin) {
          alert('Esta es una cuenta de administrador. Use el login de administrador.');
          setLoading(false);
          return;
        }
        
        // Preparar datos del usuario para el UserContext
        const userData = {
          id: data.User.Id,
          username: data.User.Name,
          email: data.User.Email,
          isAdmin: data.User.IsAdmin
        };
        
        // Guardar token en localStorage con el nombre correcto
        localStorage.setItem('userToken', data.Token);
        
        // Actualizar el contexto (esto también actualiza localStorage)
        console.log('🔑 LoginPage: Actualizando estado del usuario:', userData);
        setUser(userData);
        
        // Redirigir según el tipo de usuario
        if (data.User.IsAdmin) {
          navigate('/heero-admin');
        } else {
          navigate('/booking');
        }
      } else {
        const errorText = await response.text();
        alert(`Error en el login: ${errorText}`);
      }
    } catch (error) {
      console.error('Error:', error);
      alert('Error de conexión');
    } finally {
      setLoading(false);
    }
  };

  // Usuarios de ejemplo para mostrar
  const exampleUsers = {
    admin: [
      { email: 'admin@heero.com', password: 'admin123' },
      { email: 'admin.demo@heero.com', password: 'demo123' }
    ],
    customer: [
      { email: 'cliente@test.com', password: 'cliente123' },
      { email: 'maria.gonzalez@test.com', password: 'maria123' },
      { email: 'carlos.rodriguez@test.com', password: 'carlos123' },
      { email: 'ana.martinez@test.com', password: 'ana123' }
    ]
  };

  const fillExample = (email: string, password: string) => {
    setEmail(email);
    setPassword(password);
  };

  return (
    <div className="login-page">
      <div className="login-hero">
        <div className="login-hero-content">
          <h1>
            {userType === 'admin' ? 'Panel de Administración' : 'Acceso de Clientes'}
          </h1>
          <p>
            {userType === 'admin' 
              ? 'Gestiona tu negocio y administra citas de manera profesional'
              : 'Agenda tus citas de forma rápida y sencilla'
            }
          </p>
        </div>
      </div>

      <div className="login-container">
        <div className="login-form">
          <div className="login-header">
            <h2>Iniciar Sesión</h2>
            <p className="login-subtitle">
              {userType === 'admin' 
                ? 'Accede a tu panel de control' 
                : 'Inicia sesión para agendar citas'
              }
            </p>
          </div>
          
          <div className="user-type-selector">
            <button
              type="button"
              className={`type-btn ${userType === 'customer' ? 'active' : ''}`}
              onClick={() => setUserType('customer')}
            >
              <span className="type-icon">👤</span>
              Cliente
            </button>
            <button
              type="button"
              className={`type-btn ${userType === 'admin' ? 'active' : ''}`}
              onClick={() => setUserType('admin')}
            >
              <span className="type-icon">⚙️</span>
              Administrador
            </button>
          </div>

          <form onSubmit={handleSubmit} className="login-form-content">
            <div className="form-group">
              <label htmlFor="email">Correo Electrónico</label>
              <input
                type="email"
                id="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                required
                placeholder={`Ingresa tu email ${userType === 'admin' ? 'de administrador' : ''}`}
              />
            </div>
            <div className="form-group">
              <label htmlFor="password">Contraseña</label>
              <input
                type="password"
                id="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
                placeholder="Ingresa tu contraseña"
              />
            </div>
            
            <button type="submit" disabled={loading} className="btn btn-primary login-submit">
              {loading ? (
                <>
                  <span className="loading-spinner"></span>
                  Iniciando...
                </>
              ) : (
                <>
                  <span className="login-icon">🔐</span>
                  Iniciar Sesión
                </>
              )}
            </button>
          </form>

          {/* Usuarios de ejemplo */}
          <div className="example-users">
            <div className="example-header">
              <h4>Cuentas de Prueba Disponibles</h4>
              <p>Usa estas credenciales para probar la plataforma</p>
            </div>
            <div className="example-list">
              {exampleUsers[userType].map((user, index) => (
                <div key={index} className="example-user">
                  <div className="user-info">
                    <div className="user-email">{user.email}</div>
                    <div className="user-password">Contraseña: {user.password}</div>
                  </div>
                  <button
                    type="button"
                    className="btn btn-secondary btn-small"
                    onClick={() => fillExample(user.email, user.password)}
                  >
                    Usar Credenciales
                  </button>
                </div>
              ))}
            </div>
          </div>

          <div className="login-footer">
            <div className="login-links">
              <p>
                ¿No tienes cuenta?{' '}
                <a href={`/register?type=${userType}`} className="register-link">
                  Regístrate como {userType === 'admin' ? 'administrador' : 'cliente'}
                </a>
              </p>
              <div className="help-links">
                <a href="/" className="help-link">← Volver al inicio</a>
                <a 
                  href={`/login?type=${userType === 'admin' ? 'customer' : 'admin'}`} 
                  className="help-link"
                >
                  Cambiar a {userType === 'admin' ? 'cliente' : 'administrador'}
                </a>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default LoginPage;
