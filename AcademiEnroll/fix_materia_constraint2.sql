-- Script para limpiar datos huérfanos y crear la constraint correcta
USE [AcademiEnroll]
GO

-- 1. Ver materias con IdDocente que no existe en Docentes
SELECT m.Id, m.Nombre, m.IdDocente
FROM Materias m
LEFT JOIN Docentes d ON m.IdDocente = d.IdDocente
WHERE d.IdDocente IS NULL
GO

-- 2. Eliminar materias huérfanas (sin docente válido)
DELETE FROM Materias
WHERE IdDocente NOT IN (SELECT IdDocente FROM Docentes)
GO

-- 3. Crear la constraint correcta
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Materias_Docentes_IdDocente')
BEGIN
    ALTER TABLE [dbo].[Materias]
    ADD CONSTRAINT [FK_Materias_Docentes_IdDocente] 
    FOREIGN KEY ([IdDocente]) 
    REFERENCES [dbo].[Docentes] ([IdDocente])
    ON DELETE CASCADE
    
    PRINT 'Constraint FK_Materias_Docentes_IdDocente creada correctamente'
END
ELSE
BEGIN
    PRINT 'La constraint ya existe'
END
GO

PRINT 'Script completado exitosamente'
