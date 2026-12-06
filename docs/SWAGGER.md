# Swagger para la sustentación

Ejecutar dotnet run --launch-profile http en la carpeta del proyecto.

Abrir http://localhost:5067/swagger. La descripción OpenAPI se consulta en http://localhost:5067/swagger/v1/swagger.json.

## Operaciones principales

| Operación | Uso | Resultado esperado |
| --- | --- | --- |
| POST /api/Alquileres | Registrar cabecera y líneas | 201 con el alquiler creado |
| GET /api/Alquileres/{id} | Consultar lo guardado | 200 con cabecera y detalle |
| DELETE /api/Alquileres/{id} | Anulación lógica y reposición | 204 |
| PATCH /api/Alquileres/{id}/devolucion | Devolución y reposición | 204 |

## Ejemplo

Abrir POST /api/Alquileres y pulsar Try it out. Usar un equipo activo con al menos dos unidades. Cambiar la fecha para que sea posterior a hoy.

```json
{
  "clienteRuc": "20123456789",
  "razonSocial": "Constructora de demostración",
  "correo": "demo@example.com",
  "telefono": "987654321",
  "direccionObra": "Av. Ejemplo 123, Lima",
  "fechaInicio": "2026-12-11T12:00:00",
  "alquilerDetalles": [
    { "idEquipo": 1, "cantidad": 2, "dias": 15 }
  ]
}
```

Pulsar Execute y copiar el id devuelto. Con la carga inicial y tarifa S/ 35 el subtotal es S/ 945, la garantía S/ 200 y el total S/ 1145.

## Consultar y anular

En GET /api/Alquileres/{id}, pulsar Try it out, escribir el id nuevo y ejecutar. Debe devolver los mismos importes.

En DELETE /api/Alquileres/{id}, ejecutar con ese id. Debe responder 204. Consultar otra vez con GET y comprobar Estado igual a Anulado.

Repetir DELETE sobre el mismo alquiler. Debe responder 400 y mantener el stock sin otra reposición.

Para demostrar devolución, crear otro alquiler activo y ejecutar PATCH /api/Alquileres/{id}/devolucion. Comprobar Estado igual a Devuelto.

## Validaciones

- RUC con tres dígitos produce 400.
- Cantidad 0 produce 400.
- Días 31 produce 400.
- Fecha de hoy produce 400.
- Equipo sin unidades produce 400.
- ID de alquiler inexistente produce 404.

Al comprobar cada rechazo, corregir el dato antes de avanzar. Los registros de prueba quedan en el historial de la base local.
