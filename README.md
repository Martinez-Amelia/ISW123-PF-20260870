# BiblioUCE — Biblioteca Escolar

**Estudiante:** Cristal Amelia Martínez | **Matrícula:** 2026-0870 | **Asignatura:** ISW-123

## Qué hace
Gestiona el alta y baja de materiales bibliográficos (`Libro` y `Revista`), préstamos, devoluciones y cálculo automático de multas en formato dominicano (`es-DO`), mostrando avisos en vivo, persistiendo los datos en JSON (`biblio_datos.json`) y generando reportes asíncronos.

## Reglas clave
- **Límite por prestatario:** máximo 3 préstamos activos por persona (`NombrePrestatario`).
- **Plazo:** 7 días para libros y 3 días para revistas.
- **Multas:** RD$50/día en libros y RD$75/día en revistas, más RD$150 extra si supera los 5 días de atraso.
- **Disponibilidad y mora:** solo se presta si hay ejemplares disponibles y el prestatario no tiene préstamos atrasados. Al devolver, se calcula la multa, se acumula en el total general y se reincorpora el ejemplar.

## Cómo correrlo
1. Abre `BibliotecaEscolar.sln` en Visual Studio.
2. Guarda todo (`Ctrl + Shift + S`) y compila (`Ctrl + Shift + B`) para verificar `0` errores.
3. Ejecuta con `F5` (si no existe `biblio_datos.json`, carga datos de prueba iniciales y guarda automáticamente).
4. Prueba registrar/eliminar materiales, realizar préstamos y devoluciones, revisar la bitácora y abrir la ventana de **Reporte**.

## Mapa de requisitos

| Requisito | Ubicación principal |
| :--- | :--- |
| Flujo (`if`/`switch`, `switch` con patrones, `List`, `Dictionary`) | `Biblioteca.cs` (`CalcularMulta`, `ContarPrestamosPorCategoria`) |
| Evento (`EventHandler<T>`) + suscriptores + lambdas | `Biblioteca.cs` (`AlRegistrarAviso`), `Form1.cs` |
| `async`/`await` + progreso / cancelación | `ReporteService.cs` (`GenerarReporteAsync`), `FormReporte.cs` |
| Excepciones propias + `try`/`catch` | `Excepciones.cs` (`SinEjemplaresException`, `LimitePrestamosException`), `Form1.cs` |
| `enum`, `record`, genérico, extensiones | `Tipos.cs`, `Repositorio.cs` |
| Jerarquía + interfaz + `IComparable` + `IEnumerable` | `Material.cs` (`Libro`, `Revista`), `Prestamo.cs`, `Biblioteca.cs` |
| Atributo + Reflexión + `StringBuilder` (`es-DO`) + JSON | `Tipos.cs` (`ColumnaAttribute`), `ReporteService.cs`, `PersistenciaJson.cs` |
