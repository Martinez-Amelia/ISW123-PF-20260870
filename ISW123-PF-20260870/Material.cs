using System;

namespace BibliotecaEscolar
{
    // Contrato para elementos de la biblioteca que admiten préstamos
    public interface IPrestable
    {
        bool HayDisponibles();
        ReglaPrestamo ObtenerRegla();
    }

    // Clase base abstracta para cualquier material bibliográfico
    public abstract class Material : IPrestable
    {
        private string _codigo = "";
        private string _titulo = "";
        private int _disponibles;

        // Identificador único normalizado en mayúsculas
        [Columna("Código", 10)]
        public string Codigo
        {
            get => _codigo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código es obligatorio.");
                _codigo = value.Trim().ToUpper();
            }
        }

        // Título principal del material
        [Columna("Título", 26)]
        public string Titulo
        {
            get => _titulo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El título es obligatorio.");
                _titulo = value.Trim();
            }
        }

        // Categoría temática del material
        [Columna("Categoría", 14)]
        public string Categoria { get; set; } = "";

        // Cantidad de copias disponibles; actualiza el estado automáticamente
        [Columna("Disp.", 8)]
        public int Disponibles
        {
            get => _disponibles;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "No puede haber ejemplares negativos.");
                _disponibles = value;
                Estado = _disponibles == 0 ? EstadoMaterial.Agotado : EstadoMaterial.Disponible;
            }
        }

        public EstadoMaterial Estado { get; private set; } = EstadoMaterial.Disponible;

        protected Material(string codigo, string titulo, string categoria, int disponibles)
        {
            Codigo = codigo;
            Titulo = titulo;
            Categoria = categoria;
            EjemplaresTotales = disponibles;
            Disponibles = disponibles;
        }

        public abstract string Tipo { get; }
        public int EjemplaresTotales { get; internal set; }
        public string? Autor { get; internal set; }

        // Define días permitidos y tarifa de multa diaria según el tipo de material
        public abstract ReglaPrestamo ObtenerRegla();

        public bool HayDisponibles() => Estado == EstadoMaterial.Disponible && Disponibles > 0;

        // Descuenta una copia disponible o lanza excepción si no hay stock
        public void PrestarUno()
        {
            if (!HayDisponibles())
                throw new SinEjemplaresException($"No quedan copias disponibles de '{Titulo}'.");
            Disponibles--;
        }

        // Reincorpora una copia al inventario disponible
        public void DevolverUno() => Disponibles++;

        public override string ToString() => $"{Codigo} - {Titulo} ({Tipo}) [{Disponibles} disp.]";
    }

    // Material tipo libro: 7 días de préstamo y RD$50 por día de retraso
    public class Libro : Material
    {
        public Libro(string codigo, string titulo, string autor, string categoria, int disponibles)
            : base(codigo, titulo, categoria, disponibles)
        {
            Autor = autor;
        }

        public override string Tipo => "Libro";
        public override ReglaPrestamo ObtenerRegla() => new ReglaPrestamo(Dias: 7, MultaPorDia: 50m);
    }

    // Material tipo revista: 3 días de préstamo y RD$75 por día de retraso
    public class Revista : Material
    {
        public int Edicion { get; set; }

        public Revista(string codigo, string titulo, int edicion, string categoria, int disponibles)
            : base(codigo, titulo, categoria, disponibles)
        {
            Edicion = edicion;
        }

        public override string Tipo => "Revista";
        public override ReglaPrestamo ObtenerRegla() => new ReglaPrestamo(Dias: 3, MultaPorDia: 75m);
    }
}