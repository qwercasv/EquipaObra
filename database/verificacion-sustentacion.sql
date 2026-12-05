-- Ejecutar en SSMS sobre (localdb)\MSSQLLocalDB.
USE EquipaObraDB;
GO
-- Sustituir el valor por el número mostrado en React.
DECLARE @IdAlquiler int = (SELECT MAX(Id) FROM dbo.Alquiler);

SELECT a.Id, a.Fecha, a.ClienteRuc, a.RazonSocial, a.FechaInicio,
       a.Estado, a.Subtotal, a.GarantiaTotal, a.Total
FROM dbo.Alquiler a WHERE a.Id = @IdAlquiler;

SELECT d.IdAlquiler, e.Codigo, e.Nombre, d.Cantidad, d.Dias,
       d.TarifaDiaria, d.Descuento, d.Subtotal
FROM dbo.AlquilerDetalle d
JOIN dbo.Equipo e ON e.Id = d.IdEquipo
WHERE d.IdAlquiler = @IdAlquiler;

SELECT a.Id, a.Subtotal AS SubtotalCabecera, SUM(d.Subtotal) AS SumaDetalle,
       a.GarantiaTotal, a.Total,
       CASE WHEN a.Subtotal = SUM(d.Subtotal)
                 AND a.Total = a.Subtotal + a.GarantiaTotal
            THEN 'CORRECTO' ELSE 'REVISAR' END AS Comprobacion
FROM dbo.Alquiler a
JOIN dbo.AlquilerDetalle d ON d.IdAlquiler = a.Id
WHERE a.Id = @IdAlquiler
GROUP BY a.Id, a.Subtotal, a.GarantiaTotal, a.Total;

-- Ejecutar antes del registro, después del registro y después de anular.
SELECT Id, Codigo, Nombre, UnidadesDisponibles
FROM dbo.Equipo WHERE Codigo = 'EQ-001';

-- Carga mínima y estados conservados.
SELECT 'Categorias' AS Tabla, COUNT(*) AS Cantidad FROM dbo.CategoriaEquipo
UNION ALL SELECT 'Marcas', COUNT(*) FROM dbo.Marca
UNION ALL SELECT 'Equipos', COUNT(*) FROM dbo.Equipo
UNION ALL SELECT 'Equipos sin unidades', COUNT(*) FROM dbo.Equipo WHERE UnidadesDisponibles = 0
UNION ALL SELECT 'Alquileres', COUNT(*) FROM dbo.Alquiler;

SELECT Id, RazonSocial, Estado, Total FROM dbo.Alquiler ORDER BY Id DESC;
