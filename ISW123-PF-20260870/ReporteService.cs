
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BibliotecaEscolar
    {
        public class ReporteService
        {
            private static readonly CultureInfo CulturaDO = new CultureInfo("es-DO");

            // Usa Reflection para armar una tabla sencilla según [Columna]
            public string ConstruirTabla<T>(IEnumerable<T> elementos)
            {
                var sb = new StringBuilder();
                var props = new List<(PropertyInfo Prop, ColumnaAttribute Attr)>();

                foreach (var prop in typeof(T).GetProperties())
                {
                    var attr = prop.GetCustomAttribute<ColumnaAttribute>();
                    if (attr != null)
                        props.Add((prop, attr));
                }

                foreach (var itemProp in props)
                {
                    sb.Append(itemProp.Attr.Titulo.PadRight(itemProp.Attr.Ancho));
                }
                sb.AppendLine();
                sb.AppendLine(new string('-', 75));

                foreach (var elem in elementos)
                {
                    foreach (var itemProp in props)
                    {
                        object? valor = itemProp.Prop.GetValue(elem);
                        string texto = valor?.ToString() ?? "";
                        if (texto.Length > itemProp.Attr.Ancho - 1)
                            texto = texto.Substring(0, itemProp.Attr.Ancho - 1);

                        sb.Append(texto.PadRight(itemProp.Attr.Ancho));
                    }
                    sb.AppendLine();
                }

                return sb.ToString();
            }

            // Reporte asíncrono con progreso y cancelación
            public async Task<string> GenerarReporteAsync(
                Biblioteca biblioteca,
                DateTime fechaCorte,
                IProgress<int>? progreso,
                CancellationToken token)
            {
                var sb = new StringBuilder();
                sb.AppendLine("REPORTE GENERAL - BIBLIOTECA ESCOLAR");
                sb.AppendLine($"Fecha de corte: {fechaCorte.ToString("dd/MM/yyyy", CulturaDO)}");
                sb.AppendLine(new string('=', 75));
                sb.AppendLine();

                var listaPrestamos = new List<Prestamo>(biblioteca);
                int totalPasos = Math.Max(1, listaPrestamos.Count);

                for (int i = 0; i < listaPrestamos.Count; i++)
                {
                    token.ThrowIfCancellationRequested();

                    var p = listaPrestamos[i];
                    decimal multaEstimada = p.Estado == EstadoPrestamo.Devuelto
                        ? p.Multa
                        : biblioteca.CalcularMulta(p, fechaCorte);

                    sb.AppendLine($"{p.Id} | {p.NombreEstudiante} | {p.TituloMaterial} | Estado: {p.Estado} | Multa: {multaEstimada.FormatoRD()}");

                    int porcentaje = (int)(((i + 1) / (double)totalPasos) * 100);
                    progreso?.Report(porcentaje);

                    // Pausa pequeña para que se note el progreso y se pueda cancelar
                    await Task.Delay(250, token);
                }

                sb.AppendLine();
                sb.AppendLine("Préstamos por categoría:");
                foreach (var par in biblioteca.ContarPrestamosPorCategoria())
                {
                    sb.AppendLine($" - {par.Key}: {par.Value}");
                }

                progreso?.Report(100);
                return sb.ToString();
            }
        }
    }

