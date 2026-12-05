# Preguntas para la sustentación

## ¿Qué es un formulario controlado?

Es un formulario cuyos valores viven en el estado de React. value muestra ese estado y onChange lo actualiza. Confirmacion.tsx usa datos y setDatos.

## ¿Para qué sirve preventDefault?

Evita el envío nativo del formulario y la recarga de la página. Permite validar y enviar la petición desde React.

## ¿Por qué validamos en React y también en la API?

El navegador ofrece respuesta inmediata al usuario. La API protege las reglas frente a peticiones enviadas desde cualquier cliente. Data Annotations comprueba formatos y rangos, y el servicio comprueba existencia, fechas y disponibilidad.

## ¿Cómo se muestran los errores junto a cada campo?

La API devuelve errors con claves como ClienteRuc. ApiError conserva ese diccionario y Confirmacion.tsx busca la clave correspondiente para mostrar sus mensajes.

## ¿Por qué el precio lo calcula el servidor?

El navegador puede ser manipulado. AlquilerService consulta TarifaDiaria y Garantia en la base y aplica las reglas con esos valores. El DTO de entrada de cada línea recibe IdEquipo, Cantidad y Dias.

## ¿Cuándo se aplica el descuento?

Cuando la línea supera 14 días. Quince días tienen 10 % de descuento sobre Cantidad × Dias × TarifaDiaria. La garantía se suma por unidad.

## ¿Qué es una transacción?

Agrupa cambios que deben completarse juntos. Si falla una línea del alquiler, se revierten los descuentos de stock y las inserciones. Se usa una transacción explícita porque ExecuteUpdateAsync modifica stock antes de SaveChangesAsync.

## ¿Cómo se evita alquilar stock que ya usó otra solicitud?

El UPDATE solo afecta al equipo cuando está activo y dispone de suficientes unidades. SQL Server aplica la condición y la resta en la misma actualización. Si no afecta filas, la API rechaza la solicitud.

## ¿Cómo se evita reponer dos veces?

La actualización del alquiler exige Estado igual a Activo. Solo una solicitud puede realizar esa transición. Las demás se rechazan. La transición y la reposición comparten una transacción.

## ¿Qué significa anulación lógica?

Se conserva el alquiler y sus líneas, y se cambia Estado a Anulado. Permite mantener el historial y consultar lo ocurrido.

## ¿En qué se diferencia la devolución?

Indica que el alquiler finalizó con equipos devueltos. El estado es Devuelto. El proyecto conserva ambos estados y repone las unidades al cerrar un alquiler activo.

## ¿Qué es la inyección de dependencias?

El contenedor de ASP.NET Core crea y entrega los servicios que necesita el controlador. Program.cs registra AddScoped<IAlquilerService, AlquilerService>(). Scoped crea una instancia por ámbito de petición.

## ¿Qué papel tienen controlador, servicio y contexto?

El controlador traduce HTTP a llamadas del servicio. El servicio aplica reglas del negocio. EquipaObraDbContext permite consultar y modificar SQL Server mediante EF Core.

## ¿Qué son CORS y OPTIONS?

CORS indica qué orígenes puede usar el navegador para acceder a la API. OPTIONS puede ser la consulta previa que hace el navegador antes de ciertas peticiones, como POST con JSON, PATCH o DELETE. La API debe permitir el origen, los encabezados y el método solicitado.

## ¿Qué significan los códigos HTTP?

200 devuelve una consulta exitosa. 201 crea un recurso y Location indica dónde consultarlo. 204 confirma una operación sin cuerpo de respuesta. 400 rechaza datos o reglas inválidas. 404 indica que el recurso solicitado no existe.

## ¿Por qué usar decimal?

Representa importes decimales con precisión apropiada para las operaciones monetarias del proyecto. Se redondea a dos decimales al calcular descuentos y subtotales.

## ¿Qué pasa al cambiar la tarifa después de registrar?

La línea conserva TarifaDiaria y Subtotal del momento del registro. El historial mantiene los importes guardados.

## ¿Qué conserva localStorage?

La cotización en ese navegador y origen. Puede quedar desactualizada respecto al catálogo. La API vuelve a comprobar el stock y los importes al registrar.

## ¿Qué hace GET y qué hace POST?

GET consulta. POST registra un alquiler nuevo. DELETE realiza la anulación lógica. PATCH se usa para ajustar unidades o registrar la devolución. PUT actualiza los datos de un equipo.

## ¿Por qué una interfaz y una clase?

La interfaz declara las operaciones que usa el controlador. La clase aporta la implementación. Su relación se registra en Program.cs.

## ¿Qué significan cabecera y detalle?

La cabecera identifica la operación y sus totales. El detalle contiene una fila por equipo alquilado, enlazada por IdAlquiler.

## ¿Qué debe verse en SSMS?

El número mostrado por React debe existir en Alquiler. Sus líneas deben existir en AlquilerDetalle. La suma de Subtotal de las líneas debe coincidir con Subtotal de la cabecera y Total debe ser Subtotal más GarantiaTotal.
