using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace BibliotecaEscolar
{
    public class FormReporte : Form
    {
        private readonly Biblioteca _biblioteca;
        private readonly ReporteService _reporteService;
        private readonly DateTime _fechaCorte;

        private ProgressBar _pgbAvance = null!;
        private Label _lblEstado = null!;
        private RichTextBox _rtbReporte = null!;
        private Button _btnGenerar = null!;
        private Button _btnCancelar = null!;
        private Button _btnTablaMateriales = null!;
        private CancellationTokenSource? _cts;

        public FormReporte(Biblioteca biblioteca, ReporteService reporteService, DateTime fechaCorte)
        {
            _biblioteca = biblioteca;
            _reporteService = reporteService;
            _fechaCorte = fechaCorte;

            Text = "Reportes — BiblioUCE";
            Size = new Size(780, 520);
            StartPosition = FormStartPosition.CenterParent;

            _btnGenerar = new Button { Text = "Generar reporte", Location = new Point(20, 20), Size = new Size(130, 30) };
            _btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 20), Size = new Size(100, 30), Enabled = false };
            _btnTablaMateriales = new Button { Text = "Ver tabla [Columna]", Location = new Point(270, 20), Size = new Size(150, 30) };

            _pgbAvance = new ProgressBar { Location = new Point(20, 62), Size = new Size(560, 24), Minimum = 0, Maximum = 100 };
            _lblEstado = new Label { Text = "Listo", Location = new Point(590, 66), Size = new Size(160, 20) };

            _rtbReporte = new RichTextBox
            {
                Location = new Point(20, 100),
                Size = new Size(725, 360),
                Font = new Font("Consolas", 9.5f),
                ReadOnly = true
            };

            _btnGenerar.Click += BtnGenerar_Click;
            _btnCancelar.Click += (s, e) => _cts?.Cancel();
            _btnTablaMateriales.Click += (s, e) =>
            {
                _rtbReporte.Text = _reporteService.ConstruirTabla(_biblioteca.Materiales.Todos());
            };

            Controls.AddRange(new Control[]
            {
                _btnGenerar, _btnCancelar, _btnTablaMateriales,
                _pgbAvance, _lblEstado, _rtbReporte
            });
        }

        private async void BtnGenerar_Click(object? sender, EventArgs e)
        {
            _btnGenerar.Enabled = false;
            _btnCancelar.Enabled = true;
            _pgbAvance.Value = 0;
            _lblEstado.Text = "Procesando...";
            _rtbReporte.Clear();

            _cts = new CancellationTokenSource();
            var progreso = new Progress<int>(valor =>
            {
                _pgbAvance.Value = Math.Clamp(valor, 0, 100);
                _lblEstado.Text = $"Avance: {valor}%";
            });

            try
            {
                string texto = await _reporteService.GenerarReporteAsync(_biblioteca, _fechaCorte, progreso, _cts.Token);
                _rtbReporte.Text = texto;
                _lblEstado.Text = "Completado";
            }
            catch (OperationCanceledException)
            {
                _lblEstado.Text = "Cancelado";
                _rtbReporte.Text = "La generación del reporte fue cancelada por el usuario.";
            }
            finally
            {
                _btnGenerar.Enabled = true;
                _btnCancelar.Enabled = false;
                _cts?.Dispose();
                _cts = null;
            }
        }
    }
}