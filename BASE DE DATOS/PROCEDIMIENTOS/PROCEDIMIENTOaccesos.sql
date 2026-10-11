-- =========================================
-- ACCESOS
-- =========================================

--CREAR
CREATE PROCEDURE CrearAccesos
(
    @IdAcceso INT,
    @ClaveHash VARCHAR(300)
)
AS
BEGIN
    INSERT INTO Accesos (IdAcceso, ClaveHash)
    VALUES (@IdAcceso, @ClaveHash);
END
GO


--LEER O MOSTRAR
CREATE PROCEDURE LeerAccesos
(
    @IdAcceso INT
)
AS
BEGIN
    SELECT IdAcceso, ClaveHash
    FROM Accesos
    WHERE IdAcceso = @IdAcceso;
END
GO


--ACTUALIZAR
CREATE PROCEDURE ActualizarAccesos
(
    @IdAcceso INT,
    @ClaveHash VARCHAR(300)
)
AS
BEGIN
    UPDATE Accesos
    SET ClaveHash = @ClaveHash
    WHERE IdAcceso = @IdAcceso;
END
GO

--ELIMINAR
CREATE PROCEDURE EliminarAccesos
(
    @IdAcceso INT
)
AS
BEGIN
    DELETE FROM Accesos
    WHERE IdAcceso = @IdAcceso;
END
GO
