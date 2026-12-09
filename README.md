# EquipaObra

Sistema de alquiler de equipos para construcción con React 19, TypeScript, .NET 8 y SQL Server para nuestra evaluación de IDAT.

## Preparación

Instala el SDK de .NET 8, Node.js y SQL Server LocalDB. Abre una terminal en esta carpeta.

La conexión de desarrollo está en appsettings.Development.json y utiliza (localdb)\MSSQLLocalDB con EquipaObraDB.

Ejecuta una vez para crear la base y cargar datos ficticios de demostración.

```powershell
dotnet run -- --inicializar
```

Se generan el esquema SQL en database/esquema-generado.sql, cinco categorías, cinco marcas, 22 equipos y tres alquileres. Dos equipos quedan sin stock. La inicialización conserva los equipos existentes.

## Ejecución

En una terminal ejecuta la API.

```powershell
dotnet run --launch-profile http
```

Abre http://localhost:5067/swagger para probar los endpoints.

En otra terminal ejecuta el cliente.

```powershell
cd equipaobra-front
Copy-Item .env.example .env
npm install
npm run dev
```

Abre http://localhost:5173. La URL de la API se configura en equipaobra-front/.env.

Para verificar usa dotnet build en la raíz y npm run lint y npm run build en el cliente. ESLint revisa TypeScript, las reglas de los hooks y sus dependencias; el comando rechaza también las advertencias.

## Recorrido de sustentación

1. Mostrar destacados y filtrar el catálogo por categoría y marca.
2. Abrir un equipo y explicar tarifa, garantía y disponibilidad.
3. Agregar a la cotización, cambiar cantidad y comparar 14 con 15 días.
4. Recargar y comprobar que la cotización se conserva.
5. Completar los datos de empresa con RUC de 11 dígitos que comience con 10 o 20.
6. Confirmar con una fecha posterior a hoy y mostrar el número de alquiler.
7. Consultar Alquiler y AlquilerDetalle en SSMS y comparar los importes.
8. Anular desde la confirmación y comprobar stock y estado Anulado.
9. Repetir la anulación en Swagger y comprobar el rechazo sin reponer otra vez.
10. Registrar otro alquiler y demostrar la devolución con estado Devuelto.

La API calcula las tarifas, el descuento del 10 % desde 15 días por línea y la garantía por unidad. La reserva de stock usa actualizaciones condicionales dentro de una transacción. La anulación y devolución solo se permiten desde Activo y reponen stock en la misma transacción.

## Exposición de cuatro integrantes

Cada persona debe explicar el trabajo que realmente realizó. Pueden organizar el recorrido entre interfaz, API, base de datos y demostración. Cada integrante registra sus propios commits en GitHub.

Los datos iniciales son ficticios. La aplicación final se publica en Azure con los recursos descritos en docs/AZURE.md.

## Verificación realizada

La API y React compilaron correctamente. Se probaron registro con 201, tarifas tomadas del servidor, descuento desde 15 días, disminución y reposición de stock, rechazo de anulación repetida, devolución, rechazo por stock insuficiente con reversión de la operación y los tres reportes con 200.

En Chrome se recorrió catálogo, cotización, formulario, registro y anulación. Los registros de prueba se conservan con su estado para demostrar el historial.

Las tarifas, garantías y empresas de la carga inicial son ficticias. Las fichas incluyen 16 fotografías reales de Wikimedia Commons para los 22 equipos. Se reutilizan fotografías para variantes del mismo tipo. Son referenciales y pueden diferir de la marca o capacidad indicada. Sus créditos y licencias están en equipaobra-front/public/fotos/creditos.html. Para la exposición se necesita conexión a Internet para cargar Bootstrap y los iconos desde el CDN.

Los reportes conservan el conteo histórico de alquileres registrados. Sus importes y unidades excluyen alquileres anulados.

## Material de sustentación

- [Guion de diez minutos y reparto individual](docs/SUSTENTACION.md)
- [Preguntas técnicas y respuestas](docs/PREGUNTAS-TECNICAS.md)
- [Trabajo en equipo y ramas de GitHub](docs/TRABAJO-EN-EQUIPO.md)
- [Capturas y comprobación en SSMS](docs/EVIDENCIAS.md)
- [Consultas de verificación](database/verificacion-sustentacion.sql)
- [Colección de Postman](database/EquipaObra.postman_collection.json)

Repositorio del equipo en https://github.com/thanos0015/EquipaObra.

El código se preparó con asistencia de Codex. Los integrantes deben estudiar, realizar sus aportes personales y registrar sus propios commits.

- [Demostración de Swagger](docs/SWAGGER.md)

- [Publicación y enlaces de Azure](docs/AZURE.md)

- [PDF completo para estudiar entre los cuatro](docs/estudio/EquipaObra-Guia-de-estudio-4-integrantes.pdf)
- [PDF de Eduardo](docs/estudio/EquipaObra-Eduardo-Base-de-datos.pdf)
- [PDF de Cristhian](docs/estudio/EquipaObra-Cristhian-API-y-validaciones.pdf)
- [PDF de Carlos](docs/estudio/EquipaObra-Carlos-React-y-cotizacion.pdf)
- [PDF de Juan](docs/estudio/EquipaObra-Juan-Integracion-y-demostracion.pdf)
