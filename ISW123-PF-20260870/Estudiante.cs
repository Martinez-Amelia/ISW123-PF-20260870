using System;

namespace BibliotecaEscolar
{
    public class Estudiante
    {
        private string _matricula = "";
        private string _nombre = "";

        [Columna("Matrícula", 12)]
        public string Matricula
        {
            get => _matricula;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La matrícula no puede estar vacía.");
                _matricula = value.Trim().ToUpper();
            }
        }

        [Columna("Estudiante", 24)]
        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");
                _nombre = value.Trim();
            }
        }

        [Columna("Curso", 12)]
        public string Curso { get; set; }

        public decimal MultaAcumulada { get; set; }

        public Estudiante(string matricula, string nombre, string curso)
        {
            Matricula = matricula;
            Nombre = nombre;
            Curso = curso;
        }

        public override string ToString() => $"{Matricula} - {Nombre} ({Curso})";
    }
}