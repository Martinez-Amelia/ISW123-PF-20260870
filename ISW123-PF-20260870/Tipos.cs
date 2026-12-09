using System;
using System.Globalization;

namespace BibliotecaEscolar
{
    public enum EstadoMaterial
    {
        Disponible,
        Agotado
    }

    public enum EstadoPrestamo
    {
        Activo,
        Devuelto,
        Atrasado
    }

    // Record para guardar plazo y multa de cada tipo de material
    public record ReglaPrestamo(int Dias, decimal MultaPorDia);

    // Record para mandar datos cuando ocurre un evento
    public record AvisoBiblioteca(string Accion, string Detalle, DateTime Hora);

    // Atributo propio para leer columnas con Reflection en el reporte
    [AttributeUsage(AttributeTargets.Property)]
    public class ColumnaAttribute : Attribute
    {
        public string Titulo { get; }
        public int Ancho { get; }

        public ColumnaAttribute(string titulo, int ancho = 18)
        {
            Titulo = titulo;
            Ancho = ancho;
        }
    }

    // Métodos de extensión
    public static class MisExtensiones
    {
        private static readonly CultureInfo CulturaDO = new CultureInfo("es-DO");

        public static string FormatoRD(this decimal monto)
        {
            return $"RD${monto.ToString("N2", CulturaDO)}";
        }

        public static string LimpiarTexto(this string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? "" : texto.Trim();
        }
    }
}