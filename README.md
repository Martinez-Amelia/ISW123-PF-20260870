# BiblioUCE — Biblioteca Escolar
**Estudiante:** Cristal Amelia Martínez | **Matrícula:** 2026-0870 | **Asignatura:** ISW-123-50

## Qué hace
Ordena los préstamos y devoluciones de una biblioteca escolar en memoria (sin base de datos externa), valida límites y multas antes de prestar, muestra avisos en vivo al operar y genera reportes en formato dominicano (`es-DO`).

## Reglas clave
* **Máximo 3 préstamos activos** por estudiante.
* **Plazo:** 7 días para libros y 3 días para revistas.
* **Multas:** **RD$50/día** en libros y **RD$75/día** en revistas, más **RD$150** extra si pasas de 5 días de atraso.
* **Disponibilidad y mora:** solo se presta si hay ejemplares disponibles y el estudiante no tiene atrasos ni multas pendientes. Al devolver, se calcula la multa y regresa el ejemplar.

## Cómo correrlo
1. Clona el repo y abre `BibliotecaEscolar/BibliotecaEscolar.sln` en Visual Studio.
2. Dale a **`F5`** (arranca con datos de prueba listos en memoria).
3. Prueba préstamos, devoluciones, la ventana de estudiantes y el reporte.

## Mapa de requisitos
| Requisito | Ubicación principal |
| :--- | :--- |
| Flujo (`if/switch`, switch con patrones, `List`, `Dictionary`) | `Biblioteca.cs` (`CalcularMulta`, `ResumenPorCategoria`) |
| Evento (`EventHandler<T>`) + 2 suscriptores + lambdas | `Biblioteca.cs` (`AlRegistrarAviso`), `Form1.cs` |
| `async/await` + progreso / cancelación | `ReporteService.cs` (`GenerarReporteAsync`), `FormReporte.cs` |
| Excepciones propias + `try/catch` | `Excepciones.cs`, `Form1.cs` |
| `enum`, `record`, genérico, extensiones | `Enums.cs`, `Registros.cs`, `Repositorio.cs`, `Extensiones.cs` |
| Jerarquía + interfaz + `IComparable` + `IEnumerable` | `Material.cs` (`Libro`, `Revista`), `Prestamo.cs`, `Biblioteca.cs` |
| Atributo + Reflection + `StringBuilder` (`es-DO`) + búsqueda | `Atributos.cs`, `ReporteService.cs`, `FormEstudiantes.cs` (`OrdinalIgnoreCase`) |
