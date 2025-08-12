-- Script para aplicar manualmente la migración del sistema de empleados
-- Ejecutar este script en SQL Server Management Studio o cualquier cliente SQL

USE SubscriptionBookingApp;
GO

-- Verificar si las columnas ya existen antes de agregarlas
-- Agregar columnas a la tabla Users
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'Avatar')
BEGIN
    ALTER TABLE [Users] ADD [Avatar] nvarchar(500) NULL;
    PRINT 'Columna Avatar agregada a Users';
END
ELSE
    PRINT 'Columna Avatar ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'BusinessId')
BEGIN
    ALTER TABLE [Users] ADD [BusinessId] uniqueidentifier NULL;
    PRINT 'Columna BusinessId agregada a Users';
END
ELSE
    PRINT 'Columna BusinessId ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'CanManageAppointments')
BEGIN
    ALTER TABLE [Users] ADD [CanManageAppointments] bit NOT NULL DEFAULT 0;
    PRINT 'Columna CanManageAppointments agregada a Users';
END
ELSE
    PRINT 'Columna CanManageAppointments ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'CanManageServices')
BEGIN
    ALTER TABLE [Users] ADD [CanManageServices] bit NOT NULL DEFAULT 0;
    PRINT 'Columna CanManageServices agregada a Users';
END
ELSE
    PRINT 'Columna CanManageServices ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'CanViewReports')
BEGIN
    ALTER TABLE [Users] ADD [CanViewReports] bit NOT NULL DEFAULT 0;
    PRINT 'Columna CanViewReports agregada a Users';
END
ELSE
    PRINT 'Columna CanViewReports ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'CommissionPercentage')
BEGIN
    ALTER TABLE [Users] ADD [CommissionPercentage] decimal(5,2) NULL;
    PRINT 'Columna CommissionPercentage agregada a Users';
END
ELSE
    PRINT 'Columna CommissionPercentage ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'EmployeeRole')
BEGIN
    ALTER TABLE [Users] ADD [EmployeeRole] nvarchar(100) NULL;
    PRINT 'Columna EmployeeRole agregada a Users';
END
ELSE
    PRINT 'Columna EmployeeRole ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'FullName')
BEGIN
    ALTER TABLE [Users] ADD [FullName] nvarchar(200) NULL;
    PRINT 'Columna FullName agregada a Users';
END
ELSE
    PRINT 'Columna FullName ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'IsEmployee')
BEGIN
    ALTER TABLE [Users] ADD [IsEmployee] bit NOT NULL DEFAULT 0;
    PRINT 'Columna IsEmployee agregada a Users';
END
ELSE
    PRINT 'Columna IsEmployee ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'Phone')
BEGIN
    ALTER TABLE [Users] ADD [Phone] nvarchar(20) NULL;
    PRINT 'Columna Phone agregada a Users';
END
ELSE
    PRINT 'Columna Phone ya existe en Users';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'Specializations')
BEGIN
    ALTER TABLE [Users] ADD [Specializations] nvarchar(500) NULL;
    PRINT 'Columna Specializations agregada a Users';
END
ELSE
    PRINT 'Columna Specializations ya existe en Users';

-- Agregar columnas a la tabla Appointments
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Appointments]') AND name = 'AssignedEmployeeId')
BEGIN
    ALTER TABLE [Appointments] ADD [AssignedEmployeeId] uniqueidentifier NULL;
    PRINT 'Columna AssignedEmployeeId agregada a Appointments';
END
ELSE
    PRINT 'Columna AssignedEmployeeId ya existe en Appointments';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Appointments]') AND name = 'CustomerPreferredEmployee')
BEGIN
    ALTER TABLE [Appointments] ADD [CustomerPreferredEmployee] nvarchar(200) NULL;
    PRINT 'Columna CustomerPreferredEmployee agregada a Appointments';
END
ELSE
    PRINT 'Columna CustomerPreferredEmployee ya existe en Appointments';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Appointments]') AND name = 'EmployeeNotes')
BEGIN
    ALTER TABLE [Appointments] ADD [EmployeeNotes] nvarchar(1000) NULL;
    PRINT 'Columna EmployeeNotes agregada a Appointments';
END
ELSE
    PRINT 'Columna EmployeeNotes ya existe en Appointments';

-- Crear índices
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = 'IX_Users_BusinessId')
BEGIN
    CREATE INDEX [IX_Users_BusinessId] ON [Users] ([BusinessId]);
    PRINT 'Índice IX_Users_BusinessId creado';
END
ELSE
    PRINT 'Índice IX_Users_BusinessId ya existe';

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Appointments]') AND name = 'IX_Appointments_AssignedEmployeeId')
BEGIN
    CREATE INDEX [IX_Appointments_AssignedEmployeeId] ON [Appointments] ([AssignedEmployeeId]);
    PRINT 'Índice IX_Appointments_AssignedEmployeeId creado';
END
ELSE
    PRINT 'Índice IX_Appointments_AssignedEmployeeId ya existe';

-- Crear claves foráneas
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Appointments_Users_AssignedEmployeeId]'))
BEGIN
    ALTER TABLE [Appointments] ADD CONSTRAINT [FK_Appointments_Users_AssignedEmployeeId] 
        FOREIGN KEY ([AssignedEmployeeId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL;
    PRINT 'Clave foránea FK_Appointments_Users_AssignedEmployeeId creada';
END
ELSE
    PRINT 'Clave foránea FK_Appointments_Users_AssignedEmployeeId ya existe';

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Users_BusinessProfiles_BusinessId]'))
BEGIN
    ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_BusinessProfiles_BusinessId] 
        FOREIGN KEY ([BusinessId]) REFERENCES [BusinessProfiles] ([Id]) ON DELETE SET NULL;
    PRINT 'Clave foránea FK_Users_BusinessProfiles_BusinessId creada';
END
ELSE
    PRINT 'Clave foránea FK_Users_BusinessProfiles_BusinessId ya existe';

PRINT 'Script de migración completado exitosamente.';
