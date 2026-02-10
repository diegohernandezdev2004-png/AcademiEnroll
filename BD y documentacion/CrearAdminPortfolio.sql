-- Script para crear credenciales de administrador para portafolio
-- Fecha: 2026-02-09

USE AcademiEnroll;
GO

-- Verificar si el usuario ya existe y eliminarlo si es necesario
IF EXISTS (SELECT 1 FROM Usuarios WHERE Correo = 'admin@portfolio.com')
BEGIN
    DECLARE @IdUsuarioExistente INT;
    SELECT @IdUsuarioExistente = IdUsuario FROM Usuarios WHERE Correo = 'admin@portfolio.com';
    
    -- Eliminar de tabla Administrador si existe
    DELETE FROM Administrador WHERE IdUsuario = @IdUsuarioExistente;
    
    -- Eliminar de tabla Usuarios
    DELETE FROM Usuarios WHERE IdUsuario = @IdUsuarioExistente;
    
    PRINT 'Usuario existente eliminado.';
END
GO

-- Insertar nuevo usuario administrador
INSERT INTO Usuarios (Nombre, Correo, Clave, Rol)
VALUES ('Administrador Portfolio', 'admin@portfolio.com', 'Admin2026!', 'Administrador');

-- Obtener el ID del usuario recién creado
DECLARE @NuevoIdUsuario INT;
SET @NuevoIdUsuario = SCOPE_IDENTITY();

-- Insertar en la tabla Administrador
INSERT INTO Administrador (Nombre, Correo, IdUsuario)
VALUES ('Administrador Portfolio', 'admin@portfolio.com', @NuevoIdUsuario);

PRINT 'Usuario administrador creado exitosamente.';
PRINT 'Credenciales:';
PRINT 'Correo: admin@portfolio.com';
PRINT 'Contraseña: Admin2026!';
GO
