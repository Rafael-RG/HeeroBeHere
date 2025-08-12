# Guía del Sistema de Autenticación - Heero Business App

## Descripción General

El sistema de autenticación de Heero Business App permite que tanto **administradores** como **clientes** puedan registrarse, iniciar sesión y cerrar sesión de forma segura.

## Tipos de Usuario

### 1. Administradores
- Pueden gestionar servicios, citas y configuraciones del negocio
- Acceso al panel de administración
- Registro mediante endpoint específico

### 2. Clientes
- Pueden reservar citas y gestionar su perfil
- Acceso a la interfaz de reservas
- Registro mediante endpoint público
- Período de prueba de 7 días

## Endpoints de Autenticación

### Registro de Clientes
```
POST /api/auth/register
Content-Type: application/json

{
  "username": "nombre_usuario",
  "email": "usuario@email.com",
  "password": "contraseña123"
}
```

**Respuesta exitosa:**
```json
{
  "Message": "User registered successfully.",
  "UserType": "Customer"
}
```

### Registro de Administradores
```
POST /api/auth/register-admin
Content-Type: application/json

{
  "username": "admin_usuario",
  "email": "admin@empresa.com",
  "password": "admin123"
}
```

**Respuesta exitosa:**
```json
{
  "Message": "Admin registered successfully.",
  "UserType": "Administrator"
}
```

### Inicio de Sesión (Administradores y Clientes)
```
POST /api/auth/login
Content-Type: application/json

{
  "email": "usuario@email.com",
  "password": "contraseña123"
}
```

**Respuesta exitosa:**
```json
{
  "Token": "token_jwt_aqui",
  "UserId": "guid_del_usuario",
  "Email": "usuario@email.com",
  "Username": "nombre_usuario",
  "IsAdmin": false,
  "UserType": "Customer"
}
```

### Cierre de Sesión
```
POST /api/auth/logout
Authorization: Bearer {token}
```

**Respuesta exitosa:**
```json
{
  "Message": "Logout successful"
}
```

### Obtener Perfil de Usuario
```
GET /api/auth/profile
Authorization: Bearer {token}
```

**Respuesta exitosa:**
```json
{
  "Id": "guid_del_usuario",
  "Username": "nombre_usuario",
  "Email": "usuario@email.com",
  "IsAdmin": false,
  "IsActive": true,
  "CreatedAt": "2025-08-10T00:00:00Z"
}
```

## Usuarios de Prueba

### Administradores
1. **Email:** admin@heero.com  
   **Contraseña:** admin123

2. **Email:** admin.demo@heero.com  
   **Contraseña:** demo123

### Clientes
1. **Email:** cliente@test.com  
   **Contraseña:** cliente123

2. **Email:** maria.gonzalez@test.com  
   **Contraseña:** maria123

3. **Email:** carlos.rodriguez@test.com  
   **Contraseña:** carlos123

4. **Email:** ana.martinez@test.com  
   **Contraseña:** ana123

## Seguridad

- **Encriptación:** Las contraseñas se encriptan usando BCrypt
- **Tokens:** Sistema de tokens simples (se recomienda JWT para producción)
- **Validaciones:** Verificación de email único y contraseñas requeridas
- **Estado activo:** Solo usuarios activos pueden iniciar sesión

## Flujo de Autenticación

### Para Clientes:
1. Registro en `/api/auth/register`
2. Inicio de sesión en `/api/auth/login`
3. Acceso a funciones de cliente usando el token
4. Cierre de sesión en `/api/auth/logout`

### Para Administradores:
1. Registro en `/api/auth/register-admin`
2. Inicio de sesión en `/api/auth/login`
3. Acceso a funciones administrativas usando el token
4. Cierre de sesión en `/api/auth/logout`

## Estructura de la Base de Datos

### Tabla Users
- `Id` (Guid): Identificador único
- `Username` (string): Nombre de usuario
- `Email` (string): Correo electrónico (único)
- `PasswordHash` (string): Contraseña encriptada
- `IsAdmin` (bool): Indica si es administrador
- `IsActive` (bool): Estado del usuario
- `CreatedAt` (DateTime): Fecha de creación
- `TrialEndDate` (DateTime?): Fecha de fin del período de prueba (solo clientes)

## Próximos Pasos

- Implementar JWT real para mayor seguridad
- Agregar verificación de email
- Implementar recuperación de contraseña
- Agregar autenticación de dos factores
- Implementar roles más granulares
