# GitHub y aportes del equipo

Repositorio del equipo en https://github.com/thanos0015/EquipaObra.

El repositorio se preparó con asistencia de Codex. El commit de base identifica esa preparación. Cada integrante configura su propia identidad y registra el trabajo que haya realizado y comprobado.

## Ramas de preparación

| Integrante | Rama | Trabajo personal propuesto |
| --- | --- | --- |
| Eduardo Cordova | eduardo/base-datos | Revisar el esquema y ejecutar las consultas de verificación. Añadir una explicación propia de las relaciones y los resultados comprobados. |
| Cristhian Huamani | cristhian/api-validaciones | Ampliar la colección de Postman con casos de RUC inválido, fecha inválida, falta de stock y anulación repetida. Explicar las respuestas obtenidas. |
| Carlos Saldaña | carlos/interfaz-react | Revisar los componentes y probar filtros, cotización y persistencia en móvil. Añadir sus observaciones y mejorar las etiquetas accesibles de los controles. |
| Juan Villarreal | juan/integracion | Ejecutar el recorrido completo, registrar evidencias propias de API y SQL y documentar el ensayo con fecha, duración y problemas resueltos. |

## Flujo de cada integrante

Clonar el repositorio desde su propia cuenta de GitHub y configurar su nombre y correo de commits en esa copia. El correo debe ser el asociado a su cuenta o el correo privado que proporciona GitHub.

Ejemplo para Eduardo después de clonar.

```powershell
git switch eduardo/base-datos
git pull --ff-only
# Realizar y comprobar el cambio personal
git status
git add database docs
git commit -m "Documenta relaciones y resultados verificados en SQL Server"
git push -u origin eduardo/base-datos
```

Cada integrante adapta la rama y añade únicamente los archivos correspondientes a su cambio. Abrir una pull request hacia main con una explicación de lo realizado y cómo se comprobó. Otro compañero revisa antes de integrar.

## Acceso

El repositorio se creó privado. El propietario puede invitar a sus compañeros desde Settings → Collaborators usando sus usuarios exactos. Para mostrarlo al profesor se necesita darle acceso o acordar la visibilidad del repositorio.

## Preparación individual

1. Leer el bloque asignado en SUSTENTACION.md.
2. Abrir los archivos que se mencionan y localizar las reglas.
3. Ejecutar el caso de prueba del bloque.
4. Redactar con palabras propias qué hizo, por qué y qué resultado obtuvo.
5. Guardar su aporte y revisarlo en GitHub.

Crear una rama prepara el espacio de trabajo. El aporte personal queda demostrado por los cambios y la explicación del integrante.
