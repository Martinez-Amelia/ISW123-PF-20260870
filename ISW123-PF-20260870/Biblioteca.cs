
using System;
using System.Collections;
using System.Collections.Generic;

namespace BibliotecaEscolar
    {
        public class Biblioteca : IEnumerable<Prestamo>
        {
            public Repositorio<Material> Materiales { get; } = new Repositorio<Material>();
            public Repositorio<Estudiante> Estudiantes { get; } = new Repositorio<Estudiante>();
            private readonly List<Prestamo> _prestamos = new List<Prestamo>();
            private int _contadorPrestamos = 1;

            // Evento propio con EventHandler<T>
            public event EventHandler<AvisoBiblioteca>? AlRegistrarAviso;

            public void EmitirAviso(string accion, string detalle)
            {
                AlRegistrarAviso?.Invoke(this, new AvisoBiblioteca(accion, detalle, DateTime.Now));
            }

        // Cálculo de multa usando expresión switch con patrones
        public decimal CalcularMulta(Prestamo prestamo, DateTime fechaActual)
        {
            int diasRetraso = prestamo.DiasRetraso(fechaActual);
            if (diasRetraso <= 0)
                return 0m;

            decimal tarifaDia = prestamo.Material.ObtenerRegla().MultaPorDia;

            return prestamo.Material switch
            {
                Libro when diasRetraso > 5 => (diasRetraso * tarifaDia) + 150m,
                Revista when diasRetraso > 3 => (diasRetraso * tarifaDia) + 100m,
                _ => diasRetraso * tarifaDia
            };
        
            }

            public Prestamo RealizarPrestamo(Estudiante estudiante, Material material, DateTime fecha)
            {
                if (estudiante.MultaAcumulada > 0)
                    throw new EstudianteConMoraException($"{estudiante.Nombre} tiene multa pendiente de {estudiante.MultaAcumulada.FormatoRD()}.");

                int activos = 0;
                foreach (var p in _prestamos)
                {
                    if (p.Estudiante == estudiante && p.Estado != EstadoPrestamo.Devuelto)
                        activos++;
                }

                if (activos >= 3)
                    throw new LimitePrestamosException($"{estudiante.Nombre} ya alcanzó el máximo de 3 préstamos activos.");

                material.PrestarUno(); // Lanza SinEjemplaresException si no hay disponibles

                string id = $"PR-{_contadorPrestamos:000}";
                _contadorPrestamos++;

                var prestamo = new Prestamo(id, estudiante, material, fecha);
                _prestamos.Add(prestamo);

                EmitirAviso("PRÉSTAMO", $"{estudiante.Nombre} llevó '{material.Titulo}' (vence {prestamo.VenceTexto}).");
                return prestamo;
            }

            public decimal DevolverPrestamo(Prestamo prestamo, DateTime fechaDevolucion)
            {
                if (prestamo.Estado == EstadoPrestamo.Devuelto)
                    return 0m;

                decimal multa = CalcularMulta(prestamo, fechaDevolucion);
                prestamo.CerrarDevolucion(multa);
                prestamo.Material.DevolverUno();

                if (multa > 0)
                {
                    prestamo.Estudiante.MultaAcumulada += multa;
                    EmitirAviso("DEVOLUCIÓN CON MULTA", $"{prestamo.NombreEstudiante} devolvió '{prestamo.TituloMaterial}' con multa de {multa.FormatoRD()}.");
                }
                else
                {
                    EmitirAviso("DEVOLUCIÓN", $"{prestamo.NombreEstudiante} devolvió '{prestamo.TituloMaterial}' a tiempo.");
                }

                return multa;
            }

            public void ActualizarAtrasos(DateTime fechaActual)
            {
                foreach (var p in _prestamos)
                {
                    p.RevisarAtraso(fechaActual);
                }
            }

            // Dictionary para contar préstamos por categoría
            public Dictionary<string, int> ContarPrestamosPorCategoria()
            {
                var conteo = new Dictionary<string, int>();
                foreach (var p in _prestamos)
                {
                    string cat = p.Material.Categoria;
                    if (conteo.ContainsKey(cat))
                        conteo[cat]++;
                    else
                        conteo[cat] = 1;
                }
                return conteo;
            }

            // IEnumerable<Prestamo> con yield return
            public IEnumerator<Prestamo> GetEnumerator()
            {
                foreach (var p in _prestamos)
                {
                    yield return p;
                }
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

      



        }
}

