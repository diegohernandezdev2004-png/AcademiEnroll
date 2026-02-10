-- Script para verificar y corregir la constraint de Materia-Docente
USE [AcademiEnroll]
GO

-- Ver las constraints actuales de la tabla Materias
SELECT 
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ColumnName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTableName,
    COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS ReferencedColumnName
FROM 
    sys.foreign_keys AS fk
INNER JOIN 
    sys.foreign_key_columns AS fc ON fk.object_id = fc.constraint_object_id
WHERE 
    OBJECT_NAME(fk.parent_object_id) = 'Materias'
GO

-- Si existe una constraint incorrecta, eliminarla
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Materia_Docente')
BEGIN
    ALTER TABLE [dbo].[Materias] DROP CONSTRAINT [FK_Materia_Docente]
    PRINT 'Constraint FK_Materia_Docente eliminada'
END
GO

-- Crear la constraint correcta
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Materias_Docentes_IdDocente')
BEGIN
    ALTER TABLE [dbo].[Materias]
    ADD CONSTRAINT [FK_Materias_Docentes_IdDocente] 
    FOREIGN KEY ([IdDocente]) 
    REFERENCES [dbo].[Docentes] ([IdDocente])
    ON DELETE CASCADE
    
    PRINT 'Constraint FK_Materias_Docentes_IdDocente creada correctamente'
END
GO

PRINT 'Script completado'
