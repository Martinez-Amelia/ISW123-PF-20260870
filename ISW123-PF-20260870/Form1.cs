
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaEscolar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // Llama al diseñador visual (en Form1.Designer.cs)
            Text = "BiblioUCE — Biblioteca Escolar";
            StartPosition = FormStartPosition.CenterScreen;

            SuscribirEventos();
            CargarDatosPrueba();
            RefrescarPantalla();
        }

        private void CargarDatosPrueba()
        {
            throw new NotImplementedException();
        }

        private readonly Biblioteca _biblioteca = new Biblioteca();
        private readonly ReporteService _reporteService = new ReporteService();

        private void RefrescarPantalla()
        {
            throw new NotImplementedException();
        }

        private void SuscribirEventos()
        {
            throw new NotImplementedException();
        }

        private void btnPrestar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbEstudiantes.SelectedItem is not Estudiante est ||
                    cmbMateriales.SelectedItem is not Material mat)
                {
                    MessageBox.Show("Selecciona un estudiante y un material.");
                    return;
                }

                _biblioteca.RealizarPrestamo(est, mat, dtpFecha.Value);
                RefrescarPantalla();
            }
            catch (EstudianteConMoraException ex)
            {
                MessageBox.Show(ex.Message, "Lector con mora", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (LimitePrestamosException ex)
            {
                MessageBox.Show(ex.Message, "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SinEjemplaresException ex)
            {
                MessageBox.Show(ex.Message, "Sin ejemplares", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDevolver_Click(object? sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow?.DataBoundItem == null)
            {
                MessageBox.Show("Selecciona un préstamo en la tabla.");
                return;
            }

            string? id = dgvPrestamos.CurrentRow.Cells["Id"].Value?.ToString();
            var prestamo = _biblioteca.FirstOrDefault(p => p.Id == id);
            if (prestamo == null) return;

            if (prestamo.Estado == EstadoPrestamo.Devuelto)
            {
                MessageBox.Show("Ese préstamo ya fue devuelto.");
                return;
            }

            _biblioteca.DevolverPrestamo(prestamo, dtpFecha.Value);
            RefrescarPantalla();
        }

        private void btnEstudiantes_Click(object? sender, EventArgs e)
        {
            using var frm = new FormEstudiantes(_biblioteca);
            frm.ShowDialog(this);
            RefrescarPantalla();
        }

        private void btnReportes_Click(object? sender, EventArgs e)
        {
            using var frm = new FormReporte(_biblioteca, _reporteService, dtpFecha.Value);
            frm.ShowDialog(this);
        }
    }
}