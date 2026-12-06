# Publicación de EquipaObra en Azure

## Aplicación final

Página web en https://equipaobra-final-thanos0015.azurewebsites.net.

Swagger en https://equipaobra-final-thanos0015.azurewebsites.net/swagger.

API en https://equipaobra-final-thanos0015.azurewebsites.net/api.

React y la API se publican en el mismo App Service. Las peticiones del navegador usan /api dentro de ese origen y las rutas de React funcionan al abrirlas directamente.

## Recursos de la versión final

- Grupo rg-equipaobra-final.
- Aplicación equipaobra-final-thanos0015.
- Plan plan-equipaobra-final, Linux F1 gratuito.
- Servidor sql-equipaobra-final-thanos0015.database.windows.net.
- Base EquipaObraDB, modalidad gratuita serverless y pausa al agotar el límite gratuito.
- Identidad administrada propia de la aplicación, con roles de lectura y escritura en la base.

El servidor SQL usa autenticación de Microsoft Entra. La conexión de la aplicación usa Authentication=Active Directory Managed Identity y cifrado con validación del certificado. El acceso de red se limita a las IP de salida de la aplicación y a la IP usada para preparar la base.

## Entorno de ejecución

El proyecto conserva el destino .NET 8 del curso. Para aplicaciones nuevas Azure ofrecía .NET 10, así que la publicación usa el entorno .NET 10 con DOTNET_ROLL_FORWARD=Major. El paquete se comprobó localmente con .NET 10 antes del despliegue.

Swagger se activa en Azure con Swagger__Habilitado=true. La cadena de conexión está en la configuración de Azure. El repositorio contiene la conexión de desarrollo a LocalDB.

## Preparar un paquete nuevo

Desde la raíz del repositorio, con las dependencias del cliente instaladas.

```powershell
./scripts/preparar-publicacion.ps1 -Destino "$env:TEMP/equipaobra-publicacion"
```

El script compila React con VITE_API_URL=/api, publica la API y copia la página compilada en wwwroot. Comprimir el contenido de la carpeta de salida y desplegar el ZIP desde Azure CLI.

## Comprobar la publicación

1. Abrir la portada y el catálogo desde un navegador.
2. Filtrar los equipos y abrir una ficha.
3. Agregar equipos, seleccionar 15 días y comprobar el descuento.
4. Registrar con datos ficticios y una fecha posterior a hoy.
5. Consultar el ID devuelto desde Swagger.
6. Anular y comprobar la reposición de unidades.
7. Crear otra operación y comprobar la devolución.

## Para la sustentación

### Reintentos de conexión

Se identificó en los registros el error temporal SQL 40613 durante la reactivación de la base. EF Core utiliza EnableRetryOnFailure con seis reintentos y un máximo de 15 segundos entre intentos. Las transacciones de registro y cierre se ejecutan dentro de CreateExecutionStrategy().ExecuteAsync. Si se pierde la confirmación del COMMIT, se consulta el ID o el estado ya guardado antes de repetir la operación. Esto reduce los fallos temporales; no garantiza disponibilidad ante una interrupción prolongada.

Referencia: [resiliencia de conexiones de EF Core](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency).

La página pública permite exponer desde otra computadora. LocalDB conserva la versión local como alternativa. Los planes gratuitos pueden tener arranque en frío después de estar inactivos. Conviene abrir la página y el catálogo antes del turno de exposición.

El banco técnico y el guion se encuentran en la carpeta docs.

## Resultado de la verificación

Se comprobó la web pública, las rutas de React, Swagger, categorías, marcas y los tres reportes. Un alquiler de dos unidades del equipo 2 durante 15 días produjo subtotal S/ 1,215, garantía S/ 240 y total S/ 1,455. La anulación y la devolución restituyeron el stock; una segunda anulación devolvió 400. Un RUC inválido devolvió 400 y una ruta de API inexistente devolvió 404.

También se registró y anuló el alquiler 6 desde React en el navegador. Las capturas 13 a 16 documentan la publicación. El detalle de las comprobaciones HTTP está en VERIFICACION-AZURE.txt.

Para crear el usuario SQL de la identidad con `WITH SID ... TYPE = E` se utilizó su **client ID**, convertido a binary(16), conforme a [CREATE USER de Microsoft](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-user-transact-sql#k-create-a-contained-database-user-from-a-microsoft-entra-principal-without-validation). Se asignaron únicamente db_datareader y db_datawriter.
