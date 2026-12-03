IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos (
        Id int IDENTITY PRIMARY KEY,
        Placa nvarchar(12) NOT NULL UNIQUE,
        Marca nvarchar(60) NOT NULL,
        Modelo nvarchar(60) NOT NULL,
        Anio int NOT NULL CHECK (Anio BETWEEN 1900 AND 2100),
        Kilometraje int NOT NULL CHECK (Kilometraje >= 0)
    );
END;

IF OBJECT_ID(N'dbo.TiposMantenimiento', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposMantenimiento (
        Id int IDENTITY PRIMARY KEY,
        Nombre nvarchar(80) NOT NULL UNIQUE,
        Descripcion nvarchar(250) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.Mantenimientos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mantenimientos (
        Id int IDENTITY PRIMARY KEY,
        IdUsuario nvarchar(450) NOT NULL REFERENCES dbo.Usuarios(Id) ON DELETE CASCADE,
        IdVehiculo int NOT NULL REFERENCES dbo.Vehiculos(Id),
        IdTipoMantenimiento int NOT NULL REFERENCES dbo.TiposMantenimiento(Id),
        Fecha date NOT NULL,
        Hora time(0) NOT NULL,
        Kilometraje int NOT NULL CHECK (Kilometraje >= 0),
        Estado nvarchar(20) NOT NULL CHECK (Estado IN (N'Pendiente', N'En proceso', N'Completado', N'Cancelado')),
        Observaciones nvarchar(500) NULL
    );
    CREATE INDEX IX_Mantenimientos_UsuarioFecha ON dbo.Mantenimientos(IdUsuario, Fecha);
END;

INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
SELECT v.* FROM (VALUES
    (N'PBA-1201', N'Chevrolet', N'Sail', 2020, 61000),
    (N'PBC-1202', N'Kia', N'Rio', 2021, 47000),
    (N'PBD-1203', N'Toyota', N'Yaris', 2019, 83000),
    (N'PBE-1204', N'Hyundai', N'Accent', 2022, 39000),
    (N'PBF-1205', N'Nissan', N'Versa', 2023, 24000)
) v(Placa, Marca, Modelo, Anio, Kilometraje)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Vehiculos WHERE Placa = v.Placa);

INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion)
SELECT t.* FROM (VALUES
    (N'Cambio de aceite', N'Reemplazo del aceite y filtro del motor.'),
    (N'Revisión de frenos', N'Inspección de pastillas, discos y líquido.'),
    (N'Alineación', N'Ajuste de la geometría de las ruedas.'),
    (N'Balanceo', N'Corrección del desequilibrio de las ruedas.'),
    (N'Revisión eléctrica', N'Diagnóstico de batería, luces y sistema de carga.')
) t(Nombre, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento WHERE Nombre = t.Nombre);
