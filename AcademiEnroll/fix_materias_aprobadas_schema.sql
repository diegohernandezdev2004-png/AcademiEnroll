-- Script para asegurar que las columnas no acepten NULL
USE [AcademiEnroll]
GO

-- Ver la estructura actual de la tabla
EXEC sp_help 'MateriasAprobadas'
GO

-- Verificar si hay más registros con NULL
SELECT * FROM MateriasAprobadas
WHERE IdEstudiante IS NULL OR IdMateria IS NULL OR Promedio IS NULL OR Estado IS NULL
GO

-- Si las columnas permiten NULL, cambiarlas a NOT NULL
-- Primero asegurarse de que no haya valores NULL
UPDATE MateriasAprobadas
SET IdEstudiante = 0
WHERE IdEstudiante IS NULL
GO

UPDATE MateriasAprobadas
SET IdMateria = 0
WHERE IdMateria IS NULL
GO

UPDATE MateriasAprobadas
SET Promedio = 0
WHERE Promedio IS NULL
GO

UPDATE MateriasAprobadas
SET Estado = 'Pendiente'
WHERE Estado IS NULL
GO

-- Ahora modificar las columnas para que no acepten NULL
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MateriasAprobadas]') AND name = 'IdEstudiante' AND is_nullable = 1)
BEGIN
    ALTER TABLE MateriasAprobadas
    ALTER COLUMN IdEstudiante INT NOT NULL
    PRINT 'IdEstudiante cambiado a NOT NULL'
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MateriasAprobadas]') AND name = 'IdMateria' AND is_nullable = 1)
BEGIN
    ALTER TABLE MateriasAprobadas
    ALTER COLUMN IdMateria INT NOT NULL
    PRINT 'IdMateria cambiado a NOT NULL'
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MateriasAprobadas]') AND name = 'Promedio' AND is_nullable = 1)
BEGIN
    ALTER TABLE MateriasAprobadas
    ALTER COLUMN Promedio DECIMAL(5,1) NOT NULL
    PRINT 'Promedio cambiado a NOT NULL'
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MateriasAprobadas]') AND name = 'Estado' AND is_nullable = 1)
BEGIN
    ALTER TABLE MateriasAprobadas
    ALTER COLUMN Estado NVARCHAR(MAX) NOT NULL
    PRINT 'Estado cambiado a NOT NULL'
END
GO

PRINT 'Estructura de MateriasAprobadas corregida'
