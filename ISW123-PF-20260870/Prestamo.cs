using BibliotecaEscolar;
using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaEscolar
{
    public class Prestamo : IComparable<Prestamo>
    {
        [Columna("ID", 8)]
        public string Id { get; }

        public Estudiante Estudiante { get; }
        public Material Material { get; }

        [Columna("Estudiante", 22)]
        public string NombreEstudiante => Estudiante.Nombre;

        [Columna("Material", 24)]
        public string TituloMaterial => Material.Titulo;

        [Columna("Vence", 12)]
        public string VenceTexto => FechaVencimiento.ToString("dd/MM/yyyy");

        [Columna("Estado", 10)]
        public EstadoPrestamo Estado { get; private set; }

        public DateTime FechaPrestamo { get; }
        public DateTime FechaVencimiento { get; }
        public decimal Multa { get; private set; }

        public Prestamo(string id, Estudiante estudiante, Material material, DateTime fechaPrestamo)
        {
            Id = id;
            Estudiante = estudiante;
            Material = material;
            FechaPrestamo = fechaPrestamo.Date;
            FechaVencimiento = FechaPrestamo.AddDays(material.ObtenerRegla().Dias);
            Estado = EstadoPrestamo.Activo;
        }

        public int DiasRetraso(DateTime fechaActual)
        {
            int dias = (fechaActual.Date - FechaVencimiento).Days;
            return dias > 0 ? dias : 0;
        }

        public void RevisarAtraso(DateTime fechaActual)
        {
            if (Estado != EstadoPrestamo.Devuelto && fechaActual.Date > FechaVencimiento)
                Estado = EstadoPrestamo.Atrasado;
        }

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

