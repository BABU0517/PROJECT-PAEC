-- =========================================
-- REGISTROS DE AGUA
-- =========================================

--CREAR
CREATE PROCEDURE CrearRegistrosAgua
(
    @IdRegistro INT,
    @FechaRegistro DATETIME,
    @CantidadLitros INT,
    @IdTipoMovimiento TINYINT,
    @NombreRegistrador VARCHAR(200),
    @IdEdificio CHAR(2)
)
AS
BEGIN
    INSERT INTO RegistrosAgua
    (
        IdRegistro,
        FechaRegistro,
        CantidadLitros,
        IdTipoMovimiento,
        NombreRegistrador,
        IdEdificio
    )
    VALUES
    (
        @IdRegistro,
        @FechaRegistro,
        @CantidadLitros,
        @IdTipoMovimiento,
        @NombreRegistrador,
        @IdEdificio
    );
END
GO

--LEER O MOSTRAR
CREATE PROCEDURE LeerRegistrosAgua
(
    @IdRegistro INT
)
AS
BEGIN
    SELECT
        IdRegistro,
        FechaRegistro,
        CantidadLitros,
        IdTipoMovimiento,
        NombreRegistrador,
        IdEdificio
    FROM RegistrosAgua
    WHERE IdRegistro = @IdRegistro;
END
GO


--ACTUALIZAR
CREATE PROCEDURE ActualizarRegistrosAgua
(
    @IdRegistro INT,
    @FechaRegistro DATETIME,
    @CantidadLitros INT,
    @IdTipoMovimiento TINYINT,
    @NombreRegistrador VARCHAR(200),
    @IdEdificio CHAR(2)
)
AS
BEGIN
    UPDATE RegistrosAgua
    SET FechaRegistro = @FechaRegistro,
        CantidadLitros = @CantidadLitros,
        IdTipoMovimiento = @IdTipoMovimiento,
        NombreRegistrador = @NombreRegistrador,
        IdEdificio = @IdEdificio
    WHERE IdRegistro = @IdRegistro;
END
GO


--ELIMINAR
CREATE PROCEDURE EliminarRegistrosAgua
(
    @IdRegistro INT
)
AS
BEGIN
    DELETE FROM RegistrosAgua
    WHERE IdRegistro = @IdRegistro;
END
GO
