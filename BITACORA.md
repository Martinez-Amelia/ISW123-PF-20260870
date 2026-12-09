# Bitácora de Desarrollo — ISW123-PF-20260870

## 2026-12-08 — Sesión 1 (2 h 00 min)
- **Hice:** Creé el repositorio `ISW123-PF-20260870`, inicialicé la solución `BibliotecaEscolar`, definí las reglas del negocio en `README.md` e implementé `Utilidades/` (`ColumnaAttribute`, `ExtensionesRD`) y `Modelos/` (`Enums`, `Registros`, `Excepciones`, `Repositorio<T>`, `MaterialBiblioteca`, `LibroTexto`, `Revista`, `Lector`, `Prestamo`).
- **Problema:** Al validar el código ISBN y el stock disponible en `MaterialBiblioteca`, un valor negativo dejaba el objeto en estado inconsistente.
- **Cómo lo resolví:** Agregué validaciones con `ArgumentException` y `ArgumentOutOfRangeException` directamente en los `set` de las propiedades de `MaterialBiblioteca` y `Lector`.
- **Commit:** `Estructura inicial, modelos de dominio y utilidades`
  
