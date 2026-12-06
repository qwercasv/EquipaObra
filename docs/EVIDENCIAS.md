# Evidencias de EquipaObra

Comprobación realizada el 5 de diciembre de 2026 en LocalDB y SSMS 20.

## Operación observada

Alquiler 7, equipo 2, dos unidades durante 15 días. La tarifa fue S/ 45 por día y la garantía S/ 120 por unidad.

| Concepto | Importe |
| --- | --- |
| Bruto | S/ 1350.00 |
| Descuento del 10 % | S/ 135.00 |
| Subtotal | S/ 1215.00 |
| Garantía total | S/ 240.00 |
| Total registrado | S/ 1455.00 |

En SSMS el alquiler figuró Activo y el equipo tenía 7 unidades disponibles. Después de anular desde React, el alquiler quedó Anulado y el equipo volvió a 9 unidades. La consulta de integridad devolvió CORRECTO.

## Capturas del flujo

### Inicio
![Inicio](capturas/01-inicio.png)

### Catálogo
![Catálogo](capturas/02-catalogo.png)

### Detalle
![Detalle](capturas/03-detalle.png)

### Cotización con descuento
![Cotización](capturas/04-cotizacion.png)

### Formulario
![Formulario](capturas/05-formulario.png)

### Alquiler activo
![Confirmación](capturas/06-alquiler-activo.png)

### Verificación en SSMS
![SSMS activo](capturas/07-ssms-activo.png)

### Anulación desde React
![Anulación](capturas/08-alquiler-anulado.png)

### Estado y stock después de anular
![SSMS anulado](capturas/09-ssms-anulado.png)

## Uso en la exposición

Las capturas documentan una operación de demostración ya realizada. Para una nueva demostración en vivo se registra otro alquiler y se usa el número devuelto por la aplicación en las consultas SQL.

### Filtro por categoría
![Catálogo filtrado](capturas/10-catalogo-filtrado.png)

### Swagger con las operaciones de la API
![Swagger](capturas/11-swagger.png)

### Consulta del alquiler desde Swagger
![Consulta Swagger](capturas/12-swagger-consulta.png)

### Publicación en Azure
![Catálogo público](capturas/13-azure-catalogo.png)
![Alquiler registrado en Azure](capturas/14-azure-alquiler.png)
![Anulación en Azure](capturas/15-azure-anulacion.png)
![Swagger público](capturas/16-azure-swagger.png)
