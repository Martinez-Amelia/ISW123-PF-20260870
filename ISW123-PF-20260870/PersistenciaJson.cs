using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BibliotecaEscolar
{
    // Estructura DTO para serializar libros y revistas en JSON
    public class RegistroMaterialJson
    {
        public string Tipo { get; set; } = "Libro";
        public string Codigo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int Edicion { get; set; } = 1;
        public string Categoria { get; set; } = string.Empty;
        public int Ejemplares { get; set; } = 1;
    }

    // Contenedor raíz del archivo JSON
    public class DatosBibliotecaJson
    {
        public decimal TotalMultasAcumuladas { get; set; }
        public List<RegistroMaterialJson> Materiales { get; set; } = new();
    }

    // Gestiona el guardado y carga local de datos en formato JSON
    public static class PersistenciaJson
    {
        // Ruta del archivo JSON junto al ejecutable de la aplicación
        private static readonly string RutaArchivo =
            Path.Combine(AppContext.BaseDirectory, "biblio_datos.json");

        // Serializa materiales y el total de multas acumuladas hacia el archivo JSON
        public static void Guardar(Biblioteca biblioteca)
        {
            if (biblioteca == null)
                throw new ArgumentNullException(nameof(biblioteca));

            var datos = new DatosBibliotecaJson
            {
                TotalMultasAcumuladas = biblioteca.TotalMultasAcumuladas
            };

            // Convierte cada material diferenciando entre Revista y Libro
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

            // Garantiza que el directorio exista antes de escribir el archivo
            string? carpeta = Path.GetDirectoryName(RutaArchivo);
            if (!string.IsNullOrWhiteSpace(carpeta))
                Directory.CreateDirectory(carpeta);

            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(datos, opciones);
            File.WriteAllText(RutaArchivo, json);
        }

        // Carga los datos guardados en el archivo JSON si existe y es válido
        public static bool IntentarCargar(Biblioteca biblioteca)
        {
            if (biblioteca == null || !File.Exists(RutaArchivo))
                return false;

            try
            {
                string json = File.ReadAllText(RutaArchivo);
                var datos = JsonSerializer.Deserialize<DatosBibliotecaJson>(json);
                if (datos == null)
                    return false;

                // Limpia materiales previos y restaura totales y catálogo
                biblioteca.Materiales.Limpiar();
                biblioteca.TotalMultasAcumuladas = datos.TotalMultasAcumuladas;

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
            catch (JsonException)
            {
                return false;
            }
        }
    }
}