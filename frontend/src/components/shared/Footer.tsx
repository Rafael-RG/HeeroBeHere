import React from 'react';

const Footer: React.FC = () => {
    return (
        <footer className="footer">
            <div className="footer-container">
                <p>&copy; {new Date().getFullYear()} Agenda Web. Todos los derechos reservados.</p>
                <p>Sistema de reservas y suscripciones</p>
            </div>
        </footer>
    );
};

export default Footer;