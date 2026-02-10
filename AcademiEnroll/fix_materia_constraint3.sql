-- Script para limpiar datos huérfanos
USE [AcademiEnroll]
GO

SET QUOTED_IDENTIFIER ON
GO

-- Ver docentes disponibles
SELECT IdDocente, Nombre FROM Docentes
GO

-- Ver materias problemáticas
SELECT m.Id, m.Nombre, m.IdDocente
FROM Materias m
LEFT JOIN Docentes d ON m.IdDocente = d.IdDocente
WHERE d.IdDocente IS NULL
GO

-- Eliminar inscripciones de materias huérfanas primero
DELETE FROM Inscripciones
WHERE IdMateria IN (
    SELECT m.Id
    FROM Materias m
    LEFT JOIN Docentes d ON m.IdDocente = d.IdDocente
    WHERE d.IdDocente IS NULL
)
GO

-- Eliminar materias aprobadas de materias huérfanas
DELETE FROM MateriasAprobadas
WHERE IdMateria IN (
    SELECT m.Id
    FROM Materias m
    LEFT JOIN Docentes d ON m.IdDocente = d.IdDocente
    WHERE d.IdDocente IS NULL
)
GO

-- Ahora eliminar las materias huérfanas
DELETE FROM Materias
WHERE Id IN (
    SELECT m.Id
    FROM Materias m
    LEFT JOIN Docentes d ON m.IdDocente = d.IdDocente
    WHERE d.IdDocente IS NULL
)
GO

-- Crear la constraint correcta
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Materias_Docentes_IdDocente')
BEGIN
    ALTER TABLE [dbo].[Materias]
    ADD CONSTRAINT [FK_Materias_Docentes_IdDocente] 
    FOREIGN KEY ([IdDocente]) 
    REFERENCES [dbo].[Docentes] ([IdDocente])
    ON DELETE CASCADE
    
    PRINT 'Constraint creada correctamente'
END
GO

PRINT 'Limpieza completada'
