/*
  OPCIONAL - DATOS DE PRUEBA para ver el Dashboard con informacion.
  Reproduce los registros de ejemplo que antes estaban escritos a mano en la vista.
  No ejecutar en una base con datos reales. Requiere Datos_Iniciales_PAEC.sql.
*/
USE PAEC;
GO

INSERT INTO dbo.RegistrosAgua (IdRegistro, FechaRegistro, CantidadLitros, IdTipoMovimiento, NombreRegistrador, IdEdificio)
SELECT v.Id, v.Fecha, v.Litros, v.Mov, v.Nombre, v.Edif
FROM (VALUES
    (9001, CONVERT(datetime,'2026-10-19 09:00'), 120, 2, 'Nahomy',  'EB'),
    (9002, CONVERT(datetime,'2026-10-22 09:00'), 200, 1, 'Cesia',   'EB'),
    (9003, CONVERT(datetime,'2026-10-27 09:00'), 100, 2, 'Mariely', 'EE'),
    (9004, CONVERT(datetime,'2026-10-29 09:00'), 350, 1, 'Laura',   'EC'),
    (9005, CONVERT(datetime,'2026-11-02 09:00'), 250, 1, 'Ana',     'EF'),
    (9006, CONVERT(datetime,'2026-11-05 09:00'),  90, 2, 'Fatima',  'EF'),
    (9007, CONVERT(datetime,'2026-11-09 09:00'), 350, 1, 'Sofia',   'EB'),
    (9008, CONVERT(datetime,'2026-11-12 09:00'), 130, 2, 'Laila',   'EB')
) AS v(Id, Fecha, Litros, Mov, Nombre, Edif)
WHERE NOT EXISTS (SELECT 1 FROM dbo.RegistrosAgua r WHERE r.IdRegistro = v.Id);
GO
