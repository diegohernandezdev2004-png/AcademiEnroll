IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'CupoMaximo'
          AND Object_ID = Object_ID(N'Materias'))
BEGIN
    ALTER TABLE Materias
    ADD CupoMaximo int NOT NULL DEFAULT 30;
END;

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'InscripcionesAbiertas'
          AND Object_ID = Object_ID(N'PeriodoGlobal'))
BEGIN
    ALTER TABLE PeriodoGlobal
    ADD InscripcionesAbiertas bit NOT NULL DEFAULT 1;
END;
