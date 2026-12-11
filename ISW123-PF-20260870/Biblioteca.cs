using System;
using System.Collections;
using System.Collections.Generic;

namespace BibliotecaEscolar
{
    public class Biblioteca : IEnumerable<Prestamo>
    {
        public Repositorio<Material> Materiales { get; } = new Repositorio<Material>();
        private readonly List<Prestamo> _prestamos = new List<Prestamo>();
        private int _contadorPrestamos = 1;
        private decimal _totalMultasAcumuladas = 0m;

        // Total acumulado de multas generadas por devoluciones atrasadas
        public decimal TotalMultasAcumuladas
        {
            get => _totalMultasAcumuladas;
            set => _totalMultasAcumuladas = value < 0m ? 0m : value;
        }

        // Evento propio con EventHandler<T> para la bitácora del sistema
        public event EventHandler<AvisoBiblioteca>? AlRegistrarAviso;

        public void EmitirAviso(string accion, string detalle)
        {
            AlRegistrarAviso?.Invoke(this, new AvisoBiblioteca(accion, detalle, DateTime.Now));
        }

        // Cálculo de multa según días de retraso y tipo de material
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

        // Valida límite de préstamos activos y disponibilidad de ejemplares antes de prestar
        public Prestamo RealizarPrestamo(string prestatario, Material material, DateTime fecha)
        {
            string nombreLimpio = prestatario.LimpiarTexto();
            if (string.IsNullOrWhiteSpace(nombreLimpio))
                nombreLimpio = "Usuario de Biblioteca";

            int activos = 0;
            foreach (var p in _prestamos)
            {
                if (p.Estado != EstadoPrestamo.Devuelto &&
                    string.Equals(p.NombrePrestatario, nombreLimpio, StringComparison.OrdinalIgnoreCase))
                {
                    activos++;
                }
            }

            if (activos >= 3)
                throw new LimitePrestamosException($"{nombreLimpio} ya alcanzó el máximo de 3 préstamos activos.");

            material.PrestarUno();

            string id = $"PR-{_contadorPrestamos:000}";
            _contadorPrestamos++;

            var prestamo = new Prestamo(id, nombreLimpio, material, fecha);
            _prestamos.Add(prestamo);

            EmitirAviso("PRÉSTAMO", $"{nombreLimpio} llevó '{material.Titulo}' (vence {prestamo.VenceTexto}).");
            return prestamo;
        }

        // Cierra el préstamo, reincorpora el ejemplar y acumula multa si corresponde
        public decimal DevolverPrestamo(Prestamo prestamo, DateTime fechaDevolucion)
        {
            if (prestamo.Estado == EstadoPrestamo.Devuelto)
                return 0m;

            decimal multa = CalcularMulta(prestamo, fechaDevolucion);
            prestamo.CerrarDevolucion(multa);
            prestamo.Material.DevolverUno();

            if (multa > 0)
            {
                _totalMultasAcumuladas += multa;
                EmitirAviso("DEVOLUCIÓN CON MULTA", $"{prestamo.NombrePrestatario} devolvió '{prestamo.TituloMaterial}' con multa de {multa.FormatoRD()}.");
            }
            else
            {
                EmitirAviso("DEVOLUCIÓN", $"{prestamo.NombrePrestatario} devolvió '{prestamo.TituloMaterial}' a tiempo.");
            }

            return multa;
        }

        // Actualiza el estado de los préstamos vencidos según la fecha indicada
        public void ActualizarAtrasos(DateTime fechaActual)
        {
            foreach (var p in _prestamos)
            {
                p.RevisarAtraso(fechaActual);
            }
        }

        // Dictionary para contar préstamos por categoría de material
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