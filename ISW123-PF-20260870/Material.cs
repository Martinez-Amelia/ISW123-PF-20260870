using System;

namespace BibliotecaEscolar
{
    public interface IPrestable
    {
        bool HayDisponibles();
        ReglaPrestamo ObtenerRegla();
    }

    public abstract class Material : IPrestable
    {
        private string _codigo = "";
        private string _titulo = "";
        private int _disponibles;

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

        [Columna("Categoría", 14)]
        public string Categoria { get; set; }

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

        public abstract ReglaPrestamo ObtenerRegla();

        public bool HayDisponibles() => Estado == EstadoMaterial.Disponible && Disponibles > 0;

        public void PrestarUno()
        {
            if (!HayDisponibles())
                throw new SinEjemplaresException($"No quedan copias disponibles de '{Titulo}'.");
            Disponibles--;
        }

        public void DevolverUno() => Disponibles++;

        public override string ToString() => $"{Codigo} - {Titulo} ({Tipo}) [{Disponibles} disp.]";
    }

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