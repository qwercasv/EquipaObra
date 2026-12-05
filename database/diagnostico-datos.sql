USE EquipaObraDB;
GO

-- Verifica el volumen mínimo indicado en Proyecto 05.
SELECT 'CategoriaEquipo' AS Tabla, COUNT(*) AS Registros FROM dbo.CategoriaEquipo
UNION ALL SELECT 'Marca', COUNT(*) FROM dbo.Marca
UNION ALL SELECT 'Equipo', COUNT(*) FROM dbo.Equipo
UNION ALL SELECT 'Alquiler', COUNT(*) FROM dbo.Alquiler
UNION ALL SELECT 'AlquilerDetalle', COUNT(*) FROM dbo.AlquilerDetalle;
GO

-- Debe haber al menos cinco categorías, cinco marcas, veintidós equipos y tres alquileres.
SELECT
  CASE WHEN (SELECT COUNT(*) FROM dbo.CategoriaEquipo) >= 5 THEN 'OK' ELSE 'FALTA' END AS Categorias,
  CASE WHEN (SELECT COUNT(*) FROM dbo.Marca) >= 5 THEN 'OK' ELSE 'FALTA' END AS Marcas,
  CASE WHEN (SELECT COUNT(*) FROM dbo.Equipo) >= 22 THEN 'OK' ELSE 'FALTA' END AS Equipos,
  CASE WHEN (SELECT COUNT(*) FROM dbo.Alquiler) >= 3 THEN 'OK' ELSE 'FALTA' END AS Alquileres;
GO

-- Debe haber al menos dos equipos sin unidades disponibles.
SELECT COUNT(*) AS EquiposSinStock
FROM dbo.Equipo
WHERE UnidadesDisponibles = 0;
GO

-- Inspección de equipos, sus relaciones y estado de inventario.
SELECT e.Id, e.Codigo, e.Nombre, c.Nombre AS Categoria, m.Nombre AS Marca,
       e.TarifaDiaria, e.Garantia, e.UnidadesDisponibles, e.RequiereOperador,
       e.Destacado, e.Activo
FROM dbo.Equipo e
INNER JOIN dbo.CategoriaEquipo c ON c.Id = e.IdCategoria
INNER JOIN dbo.Marca m ON m.Id = e.IdMarca
ORDER BY e.Nombre;
GO
