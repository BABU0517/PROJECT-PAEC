-- =========================================
-- MOVIMIENTOS
-- =========================================

--CREAR
CREATE PROCEDURE CrearMovimientos
(
    @IdTipoMovimiento TINYINT,
    @Movimiento VARCHAR(50)
)
AS
BEGIN
    INSERT INTO Movimientos (IdTipoMovimiento, Movimiento)
    VALUES (@IdTipoMovimiento, @Movimiento);
END
GO


--LEER O MOSTRAR
CREATE PROCEDURE LeerMovimientos
(
    @IdTipoMovimiento TINYINT
)
AS
BEGIN
    SELECT IdTipoMovimiento, Movimiento
    FROM Movimientos
    WHERE IdTipoMovimiento = @IdTipoMovimiento;
END
GO


--ACTUALIZAR
CREATE PROCEDURE ActualizarMovimientos
(
    @IdTipoMovimiento TINYINT,
    @Movimiento VARCHAR(50)
)
AS
BEGIN
    UPDATE Movimientos
    SET Movimiento = @Movimiento
    WHERE IdTipoMovimiento = @IdTipoMovimiento;
END
GO


--ELIMINAR
CREATE PROCEDURE EliminarMovimientos
(
    @IdTipoMovimiento TINYINT
)
AS
BEGIN
    DELETE FROM Movimientos
    WHERE IdTipoMovimiento = @IdTipoMovimiento;
END
GO