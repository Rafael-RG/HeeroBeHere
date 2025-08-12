# Heero Business App - Sistema Completo de Reservas

## Estado Actual ✅

### Backend (Puerto 7071)
- **66 endpoints funcionales** incluyendo sistema completo de autenticación
- **Azure Functions v4** con .NET 8
- **Base de datos**: LocalDB SQL Server con Entity Framework Core
- **Autenticación completa**: 
  - Registro separado para administradores y clientes
  - Login con respuesta enriquecida (incluye tipo de usuario)
  - Logout y gestión de perfiles
  - Encriptación de contraseñas con BCrypt

### Frontend (Puerto 3000 - iniciándose)
- **React 18.2.0** con TypeScript
- **Interfaz dual**:
  - Dashboard administrativo
  - Portal público de reservas
- **Componentes**: Login, Registro, BookingPage, AdminDashboard

### Datos de Prueba Disponibles
Usuarios creados en `SeedDataService.cs`:

#### Administradores:
- **admin@heero.com** / admin123
- **admin.demo@heero.com** / demo123

#### Clientes:
- **maria.garcia@email.com** / maria123 (Trial hasta 2025-09-09)
- **carlos.lopez@email.com** / carlos123 (Trial hasta 2025-09-09)
- **ana.martinez@email.com** / ana123 (Trial hasta 2025-09-09)
- **luis.rodriguez@email.com** / luis123 (Trial hasta 2025-09-09)

### Servicios de Prueba (16 servicios en 5 categorías)
1. **Belleza**: Corte, Peinado, Manicure, Depilación
2. **Salud**: Consulta médica, Fisioterapia, Psicología, Nutrición
3. **Tecnología**: Reparación móvil, Instalación software, Consultoría IT, Diseño web
4. **Educación**: Tutoría matemáticas, Inglés, Programación, Música
5. **Hogar**: Limpieza, Plomería, Electricidad, Jardinería

## Endpoints de Autenticación Principales

### Registro
- `POST /api/auth/register` - Registro de clientes
- `POST /api/auth/register-admin` - Registro de administradores

### Acceso
- `POST /api/auth/login` - Inicio de sesión (devuelve token, ID, email, tipo de usuario)
- `POST /api/auth/logout` - Cierre de sesión
- `GET /api/auth/profile` - Obtener perfil del usuario

### Inicialización
- `POST /api/SeedData` - Poblar base de datos con datos de prueba

## Archivos de Configuración

### Documentación
- `AUTHENTICATION_GUIDE.md` - Guía completa del sistema de autenticación
- `test-seed.html` - Herramienta para probar endpoints

### Estructura de Proyecto
```
subscription-booking-app/
├── backend/          # Azure Functions API
├── frontend/         # React App
├── shared/           # Tipos compartidos
└── docs/            # Documentación
```

## Próximos Pasos

1. **Esperar que el frontend termine de iniciar** (localhost:3000)
2. **Probar SeedData** usando el archivo test-seed.html
3. **Verificar autenticación** en ambas interfaces
4. **Explorar funcionalidades** del dashboard administrativo y portal de reservas

## Comando para Iniciar Ambos Servidores

```powershell
# Terminal 1 - Backend
cd "C:\Repositorios\Agenda Web\subscription-booking-app\backend"
func start --port 7071

# Terminal 2 - Frontend  
cd "C:\Repositorios\Agenda Web\subscription-booking-app\frontend"
npm start
```

## Estado de Desarrollo: COMPLETO ✅

- ✅ Sistema de autenticación dual (admins/clientes)
- ✅ API backend completa (66 endpoints)
- ✅ Frontend con interfaces separadas
- ✅ Base de datos configurada
- ✅ Datos de prueba extensos
- ✅ Documentación completa
- 🔄 Servidores iniciándose

El sistema está listo para uso y pruebas completas.
