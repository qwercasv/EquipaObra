CREATE TABLE [Alquiler] (
    [Id] int NOT NULL IDENTITY,
    [Fecha] datetime NOT NULL DEFAULT ((getdate())),
    [ClienteRuc] varchar(11) NOT NULL,
    [RazonSocial] varchar(150) NOT NULL,
    [Correo] varchar(100) NOT NULL,
    [Telefono] varchar(20) NOT NULL,
    [DireccionObra] varchar(200) NOT NULL,
    [FechaInicio] datetime NOT NULL,
    [Subtotal] decimal(10,2) NOT NULL,
    [GarantiaTotal] decimal(10,2) NOT NULL,
    [Total] decimal(10,2) NOT NULL,
    [Estado] varchar(50) NULL DEFAULT 'Activo',
    CONSTRAINT [PK__Alquiler__3214EC07EEBE8DBC] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [CategoriaEquipo] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] varchar(100) NOT NULL,
    CONSTRAINT [PK__Categori__3214EC073026D841] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Marca] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] varchar(100) NOT NULL,
    [PaisOrigen] varchar(50) NULL,
    CONSTRAINT [PK__Marca__3214EC0741FEE8EF] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Equipo] (
    [Id] int NOT NULL IDENTITY,
    [IdCategoria] int NOT NULL,
    [IdMarca] int NOT NULL,
    [Codigo] varchar(50) NOT NULL,
    [Nombre] varchar(100) NOT NULL,
    [Descripcion] varchar(255) NULL,
    [TarifaDiaria] decimal(10,2) NOT NULL,
    [Garantia] decimal(10,2) NOT NULL,
    [UnidadesDisponibles] int NOT NULL,
    [RequiereOperador] bit NOT NULL,
    [Url] varchar(255) NULL,
    [Destacado] bit NOT NULL,
    [ACTIVO] bit NOT NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK__Equipo__3214EC07F4D75430] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__Equipo__IdCatego__52593CB8] FOREIGN KEY ([IdCategoria]) REFERENCES [CategoriaEquipo] ([Id]),
    CONSTRAINT [FK__Equipo__IdMarca__534D60F1] FOREIGN KEY ([IdMarca]) REFERENCES [Marca] ([Id])
);
GO


CREATE TABLE [AlquilerDetalle] (
    [Id] int NOT NULL IDENTITY,
    [IdAlquiler] int NOT NULL,
    [IdEquipo] int NOT NULL,
    [Cantidad] int NOT NULL,
    [Dias] int NOT NULL,
    [TarifaDiaria] decimal(10,2) NOT NULL,
    [Descuento] decimal(10,2) NOT NULL,
    [Subtotal] decimal(10,2) NOT NULL,
    CONSTRAINT [PK__Alquiler__3214EC07DDE39FCE] PRIMARY KEY ([Id]),
    CONSTRAINT [FK__AlquilerD__IdAlq__619B8048] FOREIGN KEY ([IdAlquiler]) REFERENCES [Alquiler] ([Id]),
    CONSTRAINT [FK__AlquilerD__IdEqu__628FA481] FOREIGN KEY ([IdEquipo]) REFERENCES [Equipo] ([Id])
);
GO


CREATE INDEX [IX_AlquilerDetalle_IdAlquiler] ON [AlquilerDetalle] ([IdAlquiler]);
GO


CREATE INDEX [IX_AlquilerDetalle_IdEquipo] ON [AlquilerDetalle] ([IdEquipo]);
GO


CREATE UNIQUE INDEX [UQ__Categori__75E3EFCFB9F27021] ON [CategoriaEquipo] ([Nombre]);
GO


CREATE INDEX [IX_Equipo_IdCategoria] ON [Equipo] ([IdCategoria]);
GO


CREATE INDEX [IX_Equipo_IdMarca] ON [Equipo] ([IdMarca]);
GO


CREATE UNIQUE INDEX [UQ__Equipo__06370DAC05A46279] ON [Equipo] ([Codigo]);
GO


CREATE UNIQUE INDEX [UQ__Equipo__75E3EFCF00694E50] ON [Equipo] ([Nombre]);
GO


CREATE UNIQUE INDEX [UQ__Marca__75E3EFCF716126AA] ON [Marca] ([Nombre]);
GO


