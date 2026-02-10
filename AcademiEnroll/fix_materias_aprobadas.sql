-- Script para limpiar datos NULL en MateriasAprobadas
USE [AcademiEnroll]
GO

-- Ver registros con valores NULL
SELECT * FROM MateriasAprobadas
WHERE IdEstudiante IS NULL OR IdMateria IS NULL
GO

-- Eliminar registros con valores NULL
DELETE FROM MateriasAprobadas
WHERE IdEstudiante IS NULL OR IdMateria IS NULL
GO

-- Ver todos los registros restantes
SELECT COUNT(*) as TotalRegistros FROM MateriasAprobadas
GO

PRINT 'Limpieza de MateriasAprobadas completada'
