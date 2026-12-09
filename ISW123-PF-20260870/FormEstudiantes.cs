using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaEscolar
{
    public class FormEstudiantes : Form
    {
        private readonly Biblioteca _biblioteca;
        private TextBox _txtBuscar = null!;
        private DataGridView _dgvEstudiantes = null!;
        private Label _lblInfo = null!;

        public FormEstudiantes(Biblioteca biblioteca)
        {
            _biblioteca = biblioteca;
            Text = "Estudiantes y Multas";
            Size = new Size(720, 440);
            StartPosition = FormStartPosition.CenterParent;

            var lbl = new Label { Text = "Buscar por nombre o matrícula:", Location = new Point(20, 20), AutoSize = true };
            _txtBuscar = new TextBox { Location = new Point(20, 42), Width = 280 };
            var btnBuscar = new Button { Text = "Buscar", Location = new Point(310, 40), Size = new Size(90, 28) };
            var btnSaldar = new Button { Text = "Saldar multa", Location = new Point(415, 40), Size = new Size(110, 28) };

            _dgvEstudiantes = new DataGridView
            {
                Location = new Point(20, 85),
                Size = new Size(665, 260),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            _lblInfo = new Label { Text = "", Location = new Point(20, 360), Size = new Size(665, 25) };

            btnBuscar.Click += (s, e) => BuscarEstudiantes();
            _txtBuscar.TextChanged += (s, e) => BuscarEstudiantes();
            btnSaldar.Click += BtnSaldar_Click;

            Controls.AddRange(new Control[] { lbl, _txtBuscar, btnBuscar, btnSaldar, _dgvEstudiantes, _lblInfo });
            BuscarEstudiantes();
        }

        private void BuscarEstudiantes()
        {
            string filtro = _txtBuscar.Text.LimpiarTexto();

            // Búsqueda insensible a mayúsculas con OrdinalIgnoreCase
            var lista = _biblioteca.Estudiantes.Filtrar(est =>
                string.IsNullOrEmpty(filtro) ||
                est.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                est.Matricula.Contains(filtro, StringComparison.OrdinalIgnoreCase));

            _dgvEstudiantes.DataSource = lista.Select(e => new
            {
                e.Matricula,
                e.Nombre,
                e.Curso,
                MultaPendiente = e.MultaAcumulada.FormatoRD()
            }).ToList();

            _lblInfo.Text = $"Mostrando {lista.Count} estudiante(s) (búsqueda sin distinguir mayúsculas).";
        }

        private void BtnSaldar_Click(object? sender, EventArgs e)
        {
            if (_dgvEstudiantes.CurrentRow?.DataBoundItem == null) return;

            string? matricula = _dgvEstudiantes.CurrentRow.Cells["Matricula"].Value?.ToString();
            var est = _biblioteca.Estudiantes.Todos().FirstOrDefault(x => x.Matricula == matricula);
            if (est == null) return;

            if (est.MultaAcumulada <= 0)
            {
                MessageBox.Show("Este estudiante no tiene multas pendientes.");
                return;
            }

            decimal pagado = est.MultaAcumulada;
            est.MultaAcumulada = 0m;
            _biblioteca.EmitirAviso("PAGO MULTA", $"{est.Nombre} saldó {pagado.FormatoRD()}.");
            BuscarEstudiantes();
        }
    }
}
