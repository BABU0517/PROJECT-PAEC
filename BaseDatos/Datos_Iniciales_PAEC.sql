/*
  Catalogos minimos para que el formulario de registro funcione.
  Es seguro ejecutarlo varias veces (solo inserta lo que no existe).
  Ejecutar en la base de datos PAEC, despues de crear tablas y procedimientos.
*/
USE PAEC;
GO

-- Tipos de movimiento (el Dashboard usa 1 = recoleccion, 2 = envio al huerto)
INSERT INTO dbo.Movimientos (IdTipoMovimiento, Movimiento)
SELECT v.Id, v.Nombre
FROM (VALUES (1, 'Recolección'), (2, 'Envío al huerto')) AS v(Id, Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Movimientos m WHERE m.IdTipoMovimiento = v.Id);
GO

-- Edificios
INSERT INTO dbo.Edificios (IdEdificio, Edificio)
SELECT v.Id, v.Nombre
FROM (VALUES ('EA', 'Edificio A'), ('EB', 'Edificio B'), ('EC', 'Edificio C'),
             ('EE', 'Edificio E'), ('EF', 'Edificio F'),
             ('AU', 'Aulas'),      ('HU', 'Huerto')) AS v(Id, Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Edificios e WHERE e.IdEdificio = v.Id);
GO
