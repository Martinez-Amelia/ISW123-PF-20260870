using System;

namespace BibliotecaEscolar
{
    // Representa un préstamo de material bibliográfico y permite ordenarlos por vencimiento
    public class Prestamo : IComparable<Prestamo>
    {
        [Columna("ID", 8)]
        public string Id { get; }

        [Columna("Prestatario", 22)]
        public string NombrePrestatario { get; }

        public Material Material { get; }

        [Columna("Material", 24)]
        public string TituloMaterial => Material.Titulo;

        [Columna("Vence", 12)]
        public string VenceTexto => FechaVencimiento.ToString("dd/MM/yyyy");

        [Columna("Estado", 10)]
        public EstadoPrestamo Estado { get; private set; }

        public DateTime FechaPrestamo { get; }
        public DateTime FechaVencimiento { get; }
        public decimal Multa { get; private set; }

        // Inicializa el préstamo calculando la fecha límite según la regla del material
        public Prestamo(string id, string nombrePrestatario, Material material, DateTime fechaPrestamo)
        {
            Id = id;
            NombrePrestatario = string.IsNullOrWhiteSpace(nombrePrestatario)
                ? "Usuario de Biblioteca"
                : nombrePrestatario.Trim();
            Material = material;
            FechaPrestamo = fechaPrestamo.Date;
            FechaVencimiento = FechaPrestamo.AddDays(material.ObtenerRegla().Dias);
            Estado = EstadoPrestamo.Activo;
        }

        // Calcula cuántos días de retraso existen respecto a la fecha actual (mínimo 0)
        public int DiasRetraso(DateTime fechaActual)
        {
            int dias = (fechaActual.Date - FechaVencimiento).Days;
            return dias > 0 ? dias : 0;
        }

        // Marca el préstamo como atrasado si no ha sido devuelto y pasó la fecha de vencimiento
        public void RevisarAtraso(DateTime fechaActual)
        {
            if (Estado != EstadoPrestamo.Devuelto && fechaActual.Date > FechaVencimiento)
                Estado = EstadoPrestamo.Atrasado;
        }

        // Registra la multa final y cambia el estado del préstamo a devuelto
        public void CerrarDevolucion(decimal multa)
        {
            Multa = multa;
            Estado = EstadoPrestamo.Devuelto;
        }

        // Ordenar préstamos por fecha de vencimiento
        public int CompareTo(Prestamo? other)
        {
            if (other == null) return 1;
            return FechaVencimiento.CompareTo(other.FechaVencimiento);
        }
    }
}