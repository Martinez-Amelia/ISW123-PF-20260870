using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BibliotecaEscolar
{
    public class RegistroEstudianteJson
    {
        public string Matricula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Curso { get; set; } = string.Empty;
        public decimal MultaAcumulada { get; set; }
    }

    public class RegistroMaterialJson
    {
        public string Tipo { get; set; } = "Libro"; // "Libro" o "Revista"
        public string Codigo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int Edicion { get; set; } = 1;
        public string Categoria { get; set; } = string.Empty;
        public int Ejemplares { get; set; } = 1;
    }

    public class DatosBibliotecaJson
    {
        public List<RegistroEstudianteJson> Estudiantes { get; set; } = new();
        public List<RegistroMaterialJson> Materiales { get; set; } = new();
    }

    public static class PersistenciaJson
    {
        private static readonly string RutaArchivo =
            Path.Combine(AppContext.BaseDirectory, "biblio_datos.json");

        public static void Guardar(Biblioteca biblioteca)
        {
            var datos = new DatosBibliotecaJson();

            foreach (var est in biblioteca.Estudiantes.Todos())
            {
                datos.Estudiantes.Add(new RegistroEstudianteJson
                {
                    Matricula = est.Matricula,
                    Nombre = est.Nombre,
                    Curso = est.Curso,
                    MultaAcumulada = est.MultaAcumulada
                });
            }

            foreach (var mat in biblioteca.Materiales.Todos())
            {
                if (mat is Revista rev)
                {
                    datos.Materiales.Add(new RegistroMaterialJson
                    {
                        Tipo = "Revista",
                        Codigo = rev.Codigo,
                        Titulo = rev.Titulo,
                        Edicion = rev.Edicion,
                        Categoria = rev.Categoria,
                        Ejemplares = rev.EjemplaresTotales
                    });
                }
                else
                {
                    datos.Materiales.Add(new RegistroMaterialJson
                    {
                        Tipo = "Libro",
                        Codigo = mat.Codigo,
                        Titulo = mat.Titulo,
                        Autor = mat.Autor ?? string.Empty,
                        Categoria = mat.Categoria,
                        Ejemplares = mat.EjemplaresTotales
                    });
                }
            }

            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(datos, opciones);
            File.WriteAllText(RutaArchivo, json);
        }

        public static bool IntentarCargar(Biblioteca biblioteca)
        {
            if (!File.Exists(RutaArchivo))
                return false;

            string json = File.ReadAllText(RutaArchivo);
            var datos = JsonSerializer.Deserialize<DatosBibliotecaJson>(json);
            if (datos == null)
                return false;

            foreach (var item in datos.Estudiantes)
            {
                var est = new Estudiante(item.Matricula, item.Nombre, item.Curso)
                {
                    MultaAcumulada = item.MultaAcumulada
                };
                biblioteca.Estudiantes.Agregar(est);
            }

            foreach (var item in datos.Materiales)
            {
                if (string.Equals(item.Tipo, "Revista", StringComparison.OrdinalIgnoreCase))
                {
                    biblioteca.Materiales.Agregar(
                        new Revista(item.Codigo, item.Titulo, item.Edicion, item.Categoria, item.Ejemplares));
                }
                else
                {
                    biblioteca.Materiales.Agregar(
                        new Libro(item.Codigo, item.Titulo, item.Autor, item.Categoria, item.Ejemplares));
                }
            }

            return true;
        }
    }
}