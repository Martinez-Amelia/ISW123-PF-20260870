using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BibliotecaEscolar
{
    public partial class Form1 : Form
    {
        private readonly Biblioteca _biblioteca = new Biblioteca();
        private readonly ReporteService _reporteService = new ReporteService();
        private string _nombre = string.Empty;
        

        public Form1()
        {
            InitializeComponent();
            ConfigurarVentana();
            SuscribirEventos();
            InicializarDatos();
            RefrescarPantalla();
        }

        #region Inicialización y Eventos

        private void ConfigurarVentana()
        {
            Text = "BiblioUCE — Biblioteca Escolar";
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void InicializarDatos()
        {
            try
            {
                if (!PersistenciaJson.IntentarCargar(_biblioteca))
                {
                    CargarDatosPrueba();
                    PersistenciaJson.Guardar(_biblioteca);
                }
            }
            catch
            {
                CargarDatosPrueba();
            }
        }

        private void CargarDatosPrueba()
        {
            _biblioteca.Estudiantes.Agregar(new Estudiante("2026-0001", "Ana Pérez", "6to A"));
            _biblioteca.Estudiantes.Agregar(new Estudiante("2026-0002", "Carlos Pérez", "5to B"));
            _biblioteca.Estudiantes.Agregar(new Estudiante("2026-0003", "María Gómez", "6to A"));
            _biblioteca.Estudiantes.Agregar(new Estudiante("2026-0004", "Luis Rosario", "4to C"));

            _biblioteca.Materiales.Agregar(new Libro("LIB-01", "Cálculo Diferencial", "Stewart", "Ciencias", 2));
            _biblioteca.Materiales.Agregar(new Libro("LIB-02", "Cien Años de Soledad", "García Márquez", "Literatura", 1));
            _biblioteca.Materiales.Agregar(new Libro("LIB-03", "Programación en C#", "Deitel", "Tecnología", 3));
            _biblioteca.Materiales.Agregar(new Revista("REV-01", "National Geographic", 214, "Divulgacion", 2));

            var est1 = _biblioteca.Estudiantes.Todos()[0];
            var mat1 = _biblioteca.Materiales.Todos()[0];
            _biblioteca.RealizarPrestamo(est1, mat1, DateTime.Today.AddDays(-12));
        }

        private void SuscribirEventos()
        {
            _biblioteca.AlRegistrarAviso += SuscriptorBitacoraVisual;
            _biblioteca.AlRegistrarAviso += SuscriptorAlertaMulta;
        }

        private void SuscriptorBitacoraVisual(object? sender, AvisoBiblioteca e)
        {
            lstAvisos.Items.Insert(0, $"[{e.Hora:HH:mm:ss}] [{e.Accion}] {e.Detalle}");
        }

        private void SuscriptorAlertaMulta(object? sender, AvisoBiblioteca e)
        {
            if (e.Accion.Contains("MULTA", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(e.Detalle, "Aviso de multa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region Refresco de Interfaz

        private void RefrescarPantalla()
        {
            _biblioteca.ActualizarAtrasos(dtpFecha.Value);

            RefrescarCombos();
            RefrescarTablaPrestamos();
            RefrescarResumen();
        }

        private void RefrescarCombos()
        {
            var estActual = cmbEstudiantes.SelectedItem as Estudiante;
            var matActual = cmbMateriales.SelectedItem as Material;

            cmbEstudiantes.DataSource = null;
            cmbEstudiantes.DataSource = _biblioteca.Estudiantes.Todos().ToList();
            if (estActual != null) cmbEstudiantes.SelectedItem = estActual;

            cmbMateriales.DataSource = null;
            cmbMateriales.DataSource = _biblioteca.Materiales.Todos().ToList();
            if (matActual != null) cmbMateriales.SelectedItem = matActual;
        }

        private void RefrescarTablaPrestamos()
        {
            var listaOrdenada = new List<Prestamo>(_biblioteca);
            listaOrdenada.Sort();

            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = listaOrdenada.Select(p => new
            {
                p.Id,
                Estudiante = p.NombreEstudiante,
                Material = p.TituloMaterial,
                Prestamo = p.FechaPrestamo.ToString("dd/MM/yyyy"),
                Vence = p.VenceTexto,
                Estado = p.Estado.ToString(),
                Multa = (p.Estado == EstadoPrestamo.Devuelto
                    ? p.Multa
                    : _biblioteca.CalcularMulta(p, dtpFecha.Value)).FormatoRD()
            }).ToList();
        }

        private void RefrescarResumen()
        {
            int activos = _biblioteca.Count(p => p.Estado != EstadoPrestamo.Devuelto);
            decimal multasPendientes = _biblioteca.Estudiantes.Todos().Sum(x => x.MultaAcumulada);
            lblResumen.Text = $"Préstamos abiertos: {activos} | Total multas acumuladas: {multasPendientes.FormatoRD()}";
        }

        #endregion

        #region Acciones de Préstamos y Formularios

        private void btnPrestar_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbEstudiantes.SelectedItem is not Estudiante est ||
                    cmbMateriales.SelectedItem is not Material mat)
                {
                    MessageBox.Show("Selecciona un estudiante y un material.", "Selección requerida",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _biblioteca.RealizarPrestamo(est, mat, dtpFecha.Value);
                GuardarCambiosSeguro();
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
            if (dgvPrestamos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un préstamo en la tabla.", "Selección requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? id = dgvPrestamos.CurrentRow.Cells["Id"].Value?.ToString();
            var prestamo = _biblioteca.FirstOrDefault(p => p.Id == id);
            if (prestamo == null) return;

            if (prestamo.Estado == EstadoPrestamo.Devuelto)
            {
                MessageBox.Show("Ese préstamo ya fue devuelto.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _biblioteca.DevolverPrestamo(prestamo, dtpFecha.Value);
            GuardarCambiosSeguro();
            RefrescarPantalla();
        }

        private void btnEstudiantes_Click(object? sender, EventArgs e)
        {
            using var frm = new FormEstudiantes(_biblioteca);
            frm.ShowDialog(this);
            GuardarCambiosSeguro();
            RefrescarPantalla();
        }

        private void btnReportes_Click(object? sender, EventArgs e)
        {
            using var frm = new FormReporte(_biblioteca, _reporteService, dtpFecha.Value);
            frm.ShowDialog(this);
        }

        #endregion

        #region CRUD Rápido de Estudiantes y Materiales

        private void btnAgregarEstudiante_Click(object? sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string curso = txtCurso.Text.Trim();

            if (string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Completa al menos la matrícula y el nombre.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!EsTextoSinNumeros(nombre))
            {
                MessageBox.Show("El nombre del estudiante no puede contener números.", "Nombre inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }



            _biblioteca.Estudiantes.Agregar(new Estudiante(matricula, nombre, curso));
            txtMatricula.Clear();
            txtNombre.Clear();
            txtCurso.Clear();

            GuardarCambiosSeguro();
            RefrescarPantalla();
        }

             private static bool EsTextoSinNumeros(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            bool tieneLetra = false;
            foreach (char c in texto)
            {
                if (char.IsDigit(c))
                    return false;
                if (char.IsLetter(c))
                    tieneLetra = true;
            }

            return tieneLetra;
             }

        private void btnAgregarMaterial_Click(object? sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            string titulo = txtTitulo.Text.Trim();
            string autor = txtAutor.Text.Trim();
            string categoria = cmbCategoria.Text.Trim();
            int ejemplares = int.TryParse(numEjemplares.Text.Trim(), out int cant) ? cant : 0;

            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(titulo) || ejemplares <= 0)
            {
                MessageBox.Show("Ingresa código, título y al menos 1 ejemplar.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _biblioteca.Materiales.Agregar(new Libro(codigo, titulo, autor, categoria, ejemplares));
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
            numEjemplares.Text = "1";

            GuardarCambiosSeguro();
            RefrescarPantalla();
        }

        private void btnEliminarMaterial_Click(object? sender, EventArgs e)
        {
            if (cmbMateriales.SelectedItem is not Material mat)
            {
                MessageBox.Show("Selecciona un libro o material para eliminar.", "Selección requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool tienePrestamosActivos = _biblioteca.Any(p => p.Material == mat && p.Estado != EstadoPrestamo.Devuelto);
            if (tienePrestamosActivos)
            {
                MessageBox.Show("No se puede eliminar un material que tiene préstamos activos.", "Acción bloqueada",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Seguro que deseas eliminar \"{mat.Titulo}\"?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes)
                return;

            try
            {
                _biblioteca.Materiales.Eliminar(mat);
                GuardarCambiosSeguro();
                RefrescarPantalla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo eliminar el material: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Persistencia

        private void GuardarCambiosSeguro()
        {
            try
            {
                PersistenciaJson.Guardar(_biblioteca);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo guardar el archivo JSON: {ex.Message}",
                    "Aviso de guardado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            GuardarCambiosSeguro();
            base.OnFormClosing(e);
        }

        #endregion

        private void btnEliminarEstudiante_Click(object? sender, EventArgs e)
        {
            if (cmbEstudiantes.SelectedItem is not Estudiante est)
            {
                MessageBox.Show("Selecciona un estudiante para eliminar.", "Selección requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool tienePrestamosActivos = _biblioteca.Any(p => p.Estudiante == est && p.Estado != EstadoPrestamo.Devuelto);
            if (tienePrestamosActivos)
            {
                MessageBox.Show("No se puede eliminar un estudiante que tiene préstamos activos.", "Acción bloqueada",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (est.MultaAcumulada > 0)
            {
                MessageBox.Show($"No se puede eliminar a {est.Nombre} mientras tenga multa pendiente ({est.MultaAcumulada.FormatoRD()}).",
                    "Multa pendiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Seguro que deseas eliminar al estudiante \"{est.Nombre}\" ({est.Matricula})?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes)
                return;

            try
            {
                _biblioteca.Estudiantes.Eliminar(est);
                GuardarCambiosSeguro();
                RefrescarPantalla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo eliminar el estudiante: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // En btnAgregarEstudiante_Click (después de validar matrícula y nombre vacíos):
            if (!EsTextoSinNumeros(txtNombre))
            {
                MessageBox.Show("El nombre del estudiante no puede contener números.", "Nombre inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }


        }

        private bool EsTextoSinNumeros(TextBox txtNombre)
        {
            throw new NotImplementedException();
        }
    }
}
