-- Script para agregar campos de horario a la tabla Materias
-- Ejecutar este script manualmente en SQL Server Management Studio o similar

USE [AcademiEnroll]
GO

-- Verificar si las columnas ya existen antes de agregarlas
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Materias]') AND name = 'Aula')
BEGIN
    ALTER TABLE [dbo].[Materias]
    ADD [Aula] NVARCHAR(MAX) NULL
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Materias]') AND name = 'DiaSemana')
BEGIN
    ALTER TABLE [dbo].[Materias]
    ADD [DiaSemana] NVARCHAR(MAX) NULL
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Materias]') AND name = 'HoraInicio')
BEGIN
    ALTER TABLE [dbo].[Materias]
    ADD [HoraInicio] NVARCHAR(MAX) NULL
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Materias]') AND name = 'HoraFin')
BEGIN
    ALTER TABLE [dbo].[Materias]
    ADD [HoraFin] NVARCHAR(MAX) NULL
END
GO

PRINT 'Columnas de horario agregadas exitosamente a la tabla Materias'
