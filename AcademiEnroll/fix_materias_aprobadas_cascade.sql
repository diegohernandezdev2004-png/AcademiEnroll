-- Script para corregir la constraint de MateriasAprobadas
USE [AcademiEnroll]
GO

-- Eliminar la constraint incorrecta
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_MateriasAprobadas_Materias')
BEGIN
    ALTER TABLE MateriasAprobadas
    DROP CONSTRAINT FK_MateriasAprobadas_Materias
    PRINT 'Constraint FK_MateriasAprobadas_Materias eliminada'
END
GO

-- Crear la constraint correcta con CASCADE en lugar de SET NULL
ALTER TABLE MateriasAprobadas
ADD CONSTRAINT FK_MateriasAprobadas_Materias
FOREIGN KEY (IdMateria)
REFERENCES Materias(Id)
ON DELETE CASCADE
GO

PRINT 'Constraint FK_MateriasAprobadas_Materias recreada con CASCADE'
