--CREAR
CREATE PROCEDURE CrearEdificios
(
    @IdEdificio CHAR(2),
    @Edificio VARCHAR(20)
)
AS
BEGIN
    INSERT INTO Edificios (IdEdificio, Edificio)
    VALUES (@IdEdificio, @Edificio);
END
GO

EXEC CrearEdificios
    @IdEdificio = 'ZZ',
    @Edificio = 'Edificio Prueba';

SELECT * FROM Edificios;

--LEER O MOSTRAR
CREATE PROCEDURE LeerEdificios
(
    @IdEdificio CHAR(2)
)
AS
BEGIN
    SELECT IdEdificio, Edificio
    FROM Edificios
    WHERE IdEdificio = @IdEdificio;
END
GO

EXEC LeerEdificios
    @IdEdificio = 'ZZ';


--ACTUALIZAR
CREATE PROCEDURE ActualizarEdificios
(
    @IdEdificio CHAR(2),
    @Edificio VARCHAR(20)
)
AS
BEGIN
    UPDATE Edificios
    SET Edificio = @Edificio
    WHERE IdEdificio = @IdEdificio;
END
GO

EXEC ActualizarEdificios
    @IdEdificio = 'ZZ',
    @Edificio = 'Edificio Nuevo';


--ELIMINAR
CREATE PROCEDURE EliminarEdificio
(
    @IdEdificio CHAR(2)
)
AS
BEGIN
    DELETE FROM Edificios
    WHERE IdEdificio = @IdEdificio;
END
GO

SELECT *
FROM Edificios
WHERE IdEdificio = 'ZZ';

EXEC EliminarEdificio
    @IdEdificio = 'ZZ';