import React, { createContext, useContext, useState, useEffect } from 'react';

interface User {
  id: string;
  username: string;
  email: string;
  isAdmin: boolean;
}

interface UserContextType {
  user: User | null;
  setUser: (user: User | null) => void;
  logout: () => void;
  isLoading: boolean;
  checkSession: () => Promise<void>;
}

const UserContext = createContext<UserContextType | undefined>(undefined);

export const useUser = () => {
  const context = useContext(UserContext);
  if (context === undefined) {
    throw new Error('useUser must be used within a UserProvider');
  }
  return context;
};

export const UserProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [user, setUserState] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const setUser = (newUser: User | null) => {
    console.log('🔄 UserContext: Actualizando usuario:', newUser);
    setUserState(newUser);
    if (newUser) {
      localStorage.setItem('userSession', JSON.stringify(newUser));
      console.log('💾 UserContext: Datos guardados en localStorage');
    } else {
      localStorage.removeItem('userSession');
      localStorage.removeItem('userToken');
      console.log('🗑️ UserContext: Datos eliminados de localStorage');
    }
    
    // Forzar re-renderización inmediata
    setTimeout(() => {
      console.log('🔄 UserContext: Estado actual después de actualización:', newUser);
    }, 50);
  };

  const logout = () => {
    setUser(null);
  };

  const checkSession = async () => {
    try {
      setIsLoading(true);
      
      // Verificar primero si hay datos en localStorage
      const storedUser = localStorage.getItem('userSession');
      const storedToken = localStorage.getItem('userToken');
      
      console.log('🔍 UserContext: Verificando sesión...', { 
        hasStoredUser: !!storedUser, 
        hasStoredToken: !!storedToken,
        currentUser: user
      });
      
      if (storedUser && storedToken) {
        const userData = JSON.parse(storedUser);
        
        // Si ya tenemos un usuario en estado y es el mismo, no hacer nada
        if (user && user.id === userData.id) {
          console.log('✅ Usuario ya validado en memoria, skipping validación');
          return;
        }
        
        // Validar token con el servidor
        const response = await fetch('http://localhost:7071/api/auth/profile', {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${storedToken}`
          }
        });
        
        if (response.ok) {
          const validatedUserData = await response.json();
          const validUser = {
            id: validatedUserData.Id,
            username: validatedUserData.Username,
            email: validatedUserData.Email,
            isAdmin: validatedUserData.IsAdmin
          };
          setUserState(validUser);
          console.log('✅ Sesión validada exitosamente:', validatedUserData);
        } else {
          console.log('⚠️ Token no válido, limpiando sesión local');
          logout();
        }
      } else {
        setUserState(null);
        console.log('❌ No hay sesión válida');
      }
    } catch (error) {
      console.log('💥 Error verificando sesión:', error);
      logout();
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    checkSession();
  }, []);

  // DEBUG: Verificar si este useEffect se ejecuta
  useEffect(() => {
    console.log('🔧 UserContext useEffect ejecutado - user:', user);
  }, [user]);

  const value = {
    user,
    setUser,
    logout,
    isLoading,
    checkSession
  };

  return (
    <UserContext.Provider value={value}>
      {children}
    </UserContext.Provider>
  );
};
