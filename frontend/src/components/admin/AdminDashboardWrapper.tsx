import React from 'react';
import { useUser } from '../../contexts/UserContext';
import HeeroAdminDashboard from './HeeroAdminDashboard';

const AdminDashboardWrapper: React.FC = () => {
    const { user } = useUser();

    // Si no hay usuario logueado, mostrar mensaje
    if (!user) {
        return (
            <div className="admin-auth-required">
                <h2>Acceso Requerido</h2>
                <p>Debes iniciar sesión como administrador para acceder al panel de control.</p>
            </div>
        );
    }

    // Si el usuario no es admin, mostrar mensaje
    if (!user.isAdmin) {
        return (
            <div className="admin-access-denied">
                <h2>Acceso Denegado</h2>
                <p>No tienes permisos de administrador para acceder a esta página.</p>
            </div>
        );
    }

    // Si todo está bien, mostrar el dashboard con el ID real del usuario
    return <HeeroAdminDashboard adminId={user.id} />;
};

export default AdminDashboardWrapper;
