create table RegistrosAgua
(
    IdRegistro int NOT NULL,
    NombreRegistrador varchar(200) NOT NULL,
    FechaRegistro datetime default getdate(),
    CantidadLitros int NOT NULL,
    IdTipoMovimiento tinyint NOT NULL,
    IdEdificio char(2) NOT NULL,
    primary key (IdRegistro),
    foreign key (IdTipoMovimiento) references Movimientos (IdTipoMovimiento),
    foreign key (IdEdificio) references Edificios (IdEdificio)
)

-- create table Salones
-- (
--     IdSalon tinyint NOT NULL,
--     NombreSalon varchar(20) NOT NULL,
--     IdEdificio char(2) NOT NULL,
--     primary key (IdSalon),
--     foreign key (IdEdificio) references Edificios (IdEdificio)
-- )