# Sustentación de EquipaObra

Entrega del jueves 10 de diciembre de 2026. Ensayo de diez minutos.

## Equipo y reparto para estudiar

| Integrante | Bloque | Tiempo |
| --- | --- | --- |
| CORDOVA GAMBOA EDUARDO JESUS | Base de datos y relaciones | 0:00 a 2:00 |
| HUAMANI YATACO CRISTHIAN FELIX | API, validaciones y servicios | 2:00 a 4:00 |
| SALDAÑA VALDIVIA CARLOS ARTURO | React, filtros y cotización | 4:00 a 6:30 |
| VILLARREAL PANDURO JUAN VICHENNZO | Registro, anulación, devolución e integración | 6:30 a 10:00 |

Este reparto organiza la preparación. Cada integrante debe realizar su tarea, probarla y registrar su propio commit antes de atribuirse ese trabajo. La base del proyecto y su preparación cuentan con asistencia de Codex.

## Antes del ensayo

Iniciar LocalDB, la API en http://localhost:5067 y React en http://localhost:5173. Abrir Swagger y SSMS con la consulta database/verificacion-sustentacion.sql. Usar una ventana de navegador limpia y tener vacía la cotización antes de empezar.

Elegir el equipo EQ-001. En la carga de demostración cuesta S/ 35 diarios y exige S/ 100 de garantía por unidad. Si cambian los datos, recalcular el ejemplo antes de exponer.

## Eduardo — del minuto 0 al 2

“EquipaObra permite cotizar y registrar alquileres de maquinaria. La base tiene cinco tablas. CategoriaEquipo y Marca clasifican los equipos. Alquiler almacena los datos de la empresa, las fechas, el estado y los totales. AlquilerDetalle relaciona cada alquiler con los equipos y conserva cantidad, días y tarifa aplicada.”

Mostrar el esquema generado y las relaciones en EquipaObraDbContext. Explicar que una categoría y una marca pueden tener varios equipos, y un alquiler puede tener varias líneas.

Decisión que puede explicar tras estudiar el código — guardar TarifaDiaria en AlquilerDetalle permite conservar el importe aplicado aunque cambie la tarifa del catálogo.

Caso para reproducir — consultar un alquiler recién registrado y comprobar que la suma de las líneas coincide con el subtotal de la cabecera. Identificar correctamente las claves foráneas.

## Cristhian — del minuto 2 al 4

“La API recibe DTOs validados. El controlador delega las reglas en IAlquilerService. Program.cs registra qué clase implementa esa interfaz. El servidor consulta la tarifa y la garantía en SQL Server y calcula el importe.”

Mostrar el POST y el GET por ID en Swagger. Enviar un RUC incorrecto y comprobar 400. Explicar 201 para creación, 204 para actualización sin cuerpo y 404 para un recurso inexistente.

Decisión que puede explicar — el navegador envía el ID del equipo, la cantidad y los días. El importe definitivo lo calcula la API.

Caso para reproducir — enviar un campo tarifaDiaria con valor 1 desde Postman. Comprobar que la respuesta mantiene la tarifa de la base de datos.

## Carlos — del minuto 4 al 6:30

“React organiza la interfaz en componentes y obtiene los datos con fetch. Los filtros consultan la API. La cotización se comparte mediante Context y se conserva en localStorage.”

Mostrar filtro por categoría y marca, abrir el detalle y agregar un equipo. En la cotización elegir dos unidades. Comparar 14 con 15 días.

Con tarifa de S/ 35 y garantía de S/ 100, dos unidades durante 14 días generan S/ 980 de alquiler más S/ 200 de garantía, total S/ 1180. Con 15 días, el bruto es S/ 1050 y el descuento S/ 105. El subtotal es S/ 945 y el total S/ 1145.

Decisión que puede explicar — los totales visibles se derivan de las líneas. Evita mantener por separado un total que podría quedar desactualizado.

Caso para reproducir — recargar con F5 y comprobar que la cotización se conserva. Mostrar la diferencia entre estado de React y almacenamiento persistente del navegador.

## Juan — del minuto 6:30 al 10

“El formulario controlado guarda sus valores en el estado. La validación del navegador ayuda al usuario y la API vuelve a validar. Al confirmar, se registra la cabecera con sus detalles y se descuentan las unidades dentro de una transacción.”

Confirmar dos unidades durante 15 días con datos ficticios. Anotar el número de alquiler. Mostrar la confirmación, el contador en cero y el mismo registro en SSMS.

Mostrar el stock antes y después de anular. Anular desde React y consultar de nuevo el estado en SQL Server. Repetir DELETE en Swagger y comprobar el rechazo sin duplicar la reposición.

Si quedan treinta segundos, registrar otro alquiler y marcarlo Devuelto. Explicar que anulación y devolución tienen estados propios y ambas parten de Activo.

Decisión que puede explicar — una actualización condicional permite pasar de Activo al estado final una sola vez. La reposición de unidades ocurre en la misma transacción.

Caso para reproducir — intentar reservar más unidades de las disponibles. Mostrar 400 y comprobar que toda la operación se revierte.

## Criterio para las respuestas

Usar los archivos del proyecto para justificar cada explicación. Si preguntan quién implementó una parte, explicar el aporte realizado por la persona y el uso de asistencia de herramientas con precisión.

## Ensayo

Primera pasada — cada integrante explica su bloque sin memorizar frases.
Segunda pasada — hacer el recorrido con cronómetro y anotar el tiempo de cada bloque.
Tercera pasada — un compañero interrumpe con preguntas del banco técnico.

Guardar el resultado real de cada ensayo en una nota propia con fecha, duración y los problemas detectados.
