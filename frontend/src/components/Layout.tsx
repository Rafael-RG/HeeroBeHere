import React, { useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useUser } from '../contexts/UserContext';

interface LayoutProps {
  children: React.ReactNode;
  showAuthButtons?: boolean;
}

const Layout: React.FC<LayoutProps> = ({ children, showAuthButtons = true }) => {
  const navigate = useNavigate();
  const { user, logout } = useUser();

  // Debug: Monitorear cambios en el usuario
  useEffect(() => {
    console.log('🏠 Layout: Usuario cambió:', user);
  }, [user]);

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  return (
    <div className="App">
      <header className="header">
        <div className="header-container">
          <Link to="/" className="logo">
            <h1>Heero Business</h1>
          </Link>
          <nav className="nav">
            <Link to="/" className="nav-link">Inicio</Link>
            <Link to="/businesses" className="nav-link">Negocios</Link>
            <Link to="/booking" className="nav-link">Agendar Cita</Link>
            
            {user && (
              <Link to="/my-appointments" className="nav-link">
                📅 Mis Citas
              </Link>
            )}
            
            {showAuthButtons && (
              <>
                {user ? (
                  <div className="user-menu">
                    <span className="nav-link">
                      Hola, {user.username || user.email}
                    </span>
                    {user.isAdmin && (
                      <Link to="/heero-admin" className="nav-link btn">
                        Panel Admin
                      </Link>
                    )}
                    <button 
                      onClick={handleLogout}
                      className="nav-link btn btn-secondary"
                    >
                      Cerrar Sesión
                    </button>
                  </div>
                ) : (
                  <div className="auth-buttons">
                    <Link to="/login?type=customer" className="nav-link">
                      Iniciar Sesión
                    </Link>
                    <Link to="/register?type=customer" className="nav-link btn">
                      Registrarse
                    </Link>
                    <Link to="/login?type=admin" className="nav-link btn btn-admin">
                      Admin
                    </Link>
                  </div>
                )}
              </>
            )}
          </nav>
        </div>
      </header>

      <main>
        {children}
      </main>

      <footer className="footer">
        <div className="footer-container">
          <p>&copy; 2025 Heero Business. Todos los derechos reservados.</p>
          <p>Plataforma profesional de gestión de citas y reservas</p>
          <div className="footer-links">
            <Link to="/login?type=customer" className="footer-link">Clientes</Link>
            <Link to="/login?type=admin" className="footer-link">Administradores</Link>
            <Link to="/booking" className="footer-link">Agendar Cita</Link>
            {user && (
              <Link to="/my-appointments" className="footer-link">Mis Citas</Link>
            )}
          </div>
        </div>
      </footer>
    </div>
  );
};

export default Layout;
