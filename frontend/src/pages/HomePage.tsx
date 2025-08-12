import React from 'react';
import { Link } from 'react-router-dom';
import './HomePage.css';

const HomePage: React.FC = () => {
  return (
    <div className="home-page">
      <div className="hero-section">
        <div className="hero-content">
          <h1 className="hero-title">Heero Business</h1>
          <h2 className="hero-subtitle">Gestión Empresarial Inteligente</h2>
          <p className="hero-description">
            Optimiza tu negocio con nuestra plataforma integral de gestión. 
            Administra clientes, citas, pagos y notificaciones desde un solo lugar.
          </p>
          <div className="hero-buttons">
            <Link to="/businesses" className="btn btn-secondary">
              🏢 Explorar Negocios
            </Link>
            <Link to="/booking" className="btn btn-primary">
              🗓️ Reservar Cita
            </Link>
            <Link to="/login?type=admin" className="btn btn-admin">
              ⚙️ Panel Administrativo
            </Link>
          </div>
          
          <div className="auth-section">
            <p className="auth-text">¿Ya tienes cuenta?</p>
            <div className="auth-buttons">
              <Link to="/login?type=customer" className="auth-link">
                Iniciar Sesión - Cliente
              </Link>
              <span className="auth-separator">|</span>
              <Link to="/login?type=admin" className="auth-link">
                Iniciar Sesión - Administrador
              </Link>
            </div>
            <div className="register-section">
              <p className="register-text">¿No tienes cuenta?</p>
              <div className="register-buttons">
                <Link to="/register?type=customer" className="auth-link">
                  Registrarse - Cliente
                </Link>
                <span className="auth-separator">|</span>
                <Link to="/register?type=admin" className="auth-link">
                  Registrarse - Administrador
                </Link>
              </div>
            </div>
          </div>
        </div>
      </div>
      
      <div className="features-section">
        <div className="container">
          <h2 className="section-title">¿Por qué elegir Heero?</h2>
          <div className="features-grid">
            <div className="feature-card">
              <div className="feature-icon">👥</div>
              <h3>Gestión de Clientes</h3>
              <p>Administra todos tus clientes desde un panel centralizado con historial completo.</p>
            </div>
            
            <div className="feature-card">
              <div className="feature-icon">📅</div>
              <h3>Sistema de Citas</h3>
              <p>Programa y gestiona citas de manera eficiente con recordatorios automáticos.</p>
            </div>
            
            <div className="feature-card">
              <div className="feature-icon">💳</div>
              <h3>Gestión de Pagos</h3>
              <p>Procesa pagos, genera facturas y mantén un control financiero completo.</p>
            </div>
            
            <div className="feature-card">
              <div className="feature-icon">🔔</div>
              <h3>Notificaciones</h3>
              <p>Sistema inteligente de notificaciones para mantener informados a tus clientes.</p>
            </div>
            
            <div className="feature-card">
              <div className="feature-icon">⚙️</div>
              <h3>Configuración Flexible</h3>
              <p>Personaliza la plataforma según las necesidades específicas de tu negocio.</p>
            </div>
            
            <div className="feature-card">
              <div className="feature-icon">📊</div>
              <h3>Reportes y Analytics</h3>
              <p>Obtén insights valiosos sobre el rendimiento de tu negocio.</p>
            </div>
          </div>
        </div>
      </div>
      
      <div className="cta-section">
        <div className="container">
          <h2>¿Listo para comenzar?</h2>
          <p>Reserva fácilmente tu cita con nuestros profesionales o gestiona tu negocio con nuestro dashboard.</p>
          <div className="cta-buttons">
            <Link to="/booking" className="btn btn-primary">
              Reservar Cita
            </Link>
            <Link to="/login?type=admin" className="btn btn-admin">
              Gestionar Negocio
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default HomePage;
