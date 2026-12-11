/*
  PROJECT-PAEC - Procedimientos almacenados para Microsoft SQL Server
  Adaptación de la lógica CRUD de VaquitaMarina a las entidades que YA existen
  en el proyecto PAEC. No ejecutar antes de comprobar las columnas y tipos
  de las tablas en la base de datos PAEC.

  Columnas esperadas según los modelos/repositorios C# entregados:
  Edificios(IdEdificio CHAR(2), Edificio VARCHAR(20))
  Movimientos(IdTipoMovimiento TINYINT, Movimiento VARCHAR(50))
  RegistrosAgua(IdRegistro INT, FechaRegistro DATETIME, CantidadLitros INT,
                IdTipoMovimiento TINYINT, NombreRegistrador VARCHAR(200), IdEdificio CHAR(2))
*/
GO

CREATE OR ALTER PROCEDURE dbo.CrearEdificios
    @IdEdificio CHAR(2),
    @Edificio VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Edificios (IdEdificio, Edificio)
    VALUES (@IdEdificio, @Edificio);
END;
GO

CREATE OR ALTER PROCEDURE dbo.MostrarEdificios
    @IdEdificio CHAR(2)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdEdificio, Edificio
    FROM dbo.Edificios
    WHERE IdEdificio = @IdEdificio;
END;
GO

CREATE OR ALTER PROCEDURE dbo.ActualizarEdificios
    @IdEdificio CHAR(2),
    @Edificio VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Edificios
    SET Edificio = @Edificio
    WHERE IdEdificio = @IdEdificio;
END;
GO

CREATE OR ALTER PROCEDURE dbo.EliminarEdificio
    @IdEdificio CHAR(2)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Edificios
    WHERE IdEdificio = @IdEdificio;
END;
GO

CREATE OR ALTER PROCEDURE dbo.CrearMovimientos
    @IdTipoMovimiento TINYINT,
    @Movimiento VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Movimientos (IdTipoMovimiento, Movimiento)
    VALUES (@IdTipoMovimiento, @Movimiento);
END;
GO

CREATE OR ALTER PROCEDURE dbo.MostrarMovimientos
    @IdTipoMovimiento TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTipoMovimiento, Movimiento
    FROM dbo.Movimientos
    WHERE IdTipoMovimiento = @IdTipoMovimiento;
END;
GO

CREATE OR ALTER PROCEDURE dbo.ActualizarMovimientos
    @IdTipoMovimiento TINYINT,
    @Movimiento VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Movimientos
    SET Movimiento = @Movimiento
    WHERE IdTipoMovimiento = @IdTipoMovimiento;
END;
GO

CREATE OR ALTER PROCEDURE dbo.EliminarMovimientos
    @IdTipoMovimiento TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Movimientos
    WHERE IdTipoMovimiento = @IdTipoMovimiento;
END;
GO

CREATE OR ALTER PROCEDURE dbo.CrearRegistrosAgua
    @IdRegistro INT,
    @FechaRegistro DATETIME,
    @CantidadLitros INT,
    @IdTipoMovimiento TINYINT,
    @NombreRegistrador VARCHAR(200),
    @IdEdificio CHAR(2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.RegistrosAgua
        (IdRegistro, FechaRegistro, CantidadLitros, IdTipoMovimiento, NombreRegistrador, IdEdificio)
    VALUES
        (@IdRegistro, @FechaRegistro, @CantidadLitros, @IdTipoMovimiento, @NombreRegistrador, @IdEdificio);
END;
GO

CREATE OR ALTER PROCEDURE dbo.LeerRegistrosAgua
    @IdRegistro INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdRegistro, FechaRegistro, CantidadLitros, IdTipoMovimiento, NombreRegistrador, IdEdificio
    FROM dbo.RegistrosAgua
    WHERE IdRegistro = @IdRegistro;
END;
GO

CREATE OR ALTER PROCEDURE dbo.ActualizarRegistrosAgua
    @IdRegistro INT,
    @FechaRegistro DATETIME,
    @CantidadLitros INT,
    @IdTipoMovimiento TINYINT,
    @NombreRegistrador VARCHAR(200),
    @IdEdificio CHAR(2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.RegistrosAgua
    SET FechaRegistro = @FechaRegistro,
        CantidadLitros = @CantidadLitros,
        IdTipoMovimiento = @IdTipoMovimiento,
        NombreRegistrador = @NombreRegistrador,
        IdEdificio = @IdEdificio
    WHERE IdRegistro = @IdRegistro;
END;
GO

CREATE OR ALTER PROCEDURE dbo.EliminarRegistrosAgua
    @IdRegistro INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.RegistrosAgua
    WHERE IdRegistro = @IdRegistro;
END;
GO

/* =====================================================================
   PROCEDIMIENTOS PARA CONECTAR LA VISTA (Formulario) Y EL DASHBOARD
   ===================================================================== */

-- Lista de edificios para llenar el <select> del formulario.
CREATE OR ALTER PROCEDURE dbo.ListarEdificios
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdEdificio, Edificio
    FROM dbo.Edificios
    ORDER BY Edificio;
END;
GO

-- Lista de tipos de movimiento para llenar el <select> del formulario.
CREATE OR ALTER PROCEDURE dbo.ListarMovimientos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTipoMovimiento, Movimiento
    FROM dbo.Movimientos
    ORDER BY IdTipoMovimiento;
END;
GO

-- Historial completo con nombres de edificio y movimiento (Formulario y Dashboard).
CREATE OR ALTER PROCEDURE dbo.ListarRegistrosAgua
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdRegistro, r.FechaRegistro, r.CantidadLitros,
           r.IdTipoMovimiento, m.Movimiento,
           r.NombreRegistrador,
           r.IdEdificio, e.Edificio
    FROM dbo.RegistrosAgua r
    INNER JOIN dbo.Movimientos m ON m.IdTipoMovimiento = r.IdTipoMovimiento
    INNER JOIN dbo.Edificios   e ON e.IdEdificio = r.IdEdificio
    ORDER BY r.FechaRegistro DESC, r.IdRegistro DESC;
END;
GO

-- Inserta un registro generando el IdRegistro (la tabla no es IDENTITY).
-- UPDLOCK + HOLDLOCK evitan que dos capturas simultaneas obtengan el mismo Id.
-- Devuelve el Id generado.
CREATE OR ALTER PROCEDURE dbo.CrearRegistrosAguaAuto
    @FechaRegistro DATETIME,
    @CantidadLitros INT,
    @IdTipoMovimiento TINYINT,
    @NombreRegistrador VARCHAR(200),
    @IdEdificio CHAR(2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @IdRegistro INT =
        (SELECT ISNULL(MAX(IdRegistro), 0) + 1
         FROM dbo.RegistrosAgua WITH (UPDLOCK, HOLDLOCK));

    INSERT INTO dbo.RegistrosAgua
        (IdRegistro, FechaRegistro, CantidadLitros, IdTipoMovimiento, NombreRegistrador, IdEdificio)
    VALUES
        (@IdRegistro, @FechaRegistro, @CantidadLitros, @IdTipoMovimiento, @NombreRegistrador, @IdEdificio);

    COMMIT TRANSACTION;

    SELECT @IdRegistro AS IdRegistro;
END;
GO
