using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaEscolar
{
    public partial class Form1 : Form
    {
        private readonly Biblioteca _biblioteca = new Biblioteca();
        private readonly ReporteService _reporteService = new ReporteService();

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
            _biblioteca.Materiales.Agregar(new Libro("LIB-01", "Cálculo Diferencial", "Stewart", "Ciencias", 2));
            _biblioteca.Materiales.Agregar(new Libro("LIB-02", "Cien Años de Soledad", "García Márquez", "Literatura", 1));
            _biblioteca.Materiales.Agregar(new Libro("LIB-03", "Programación en C#", "Deitel", "Tecnología", 3));
            _biblioteca.Materiales.Agregar(new Revista("REV-01", "National Geographic", 214, "Divulgacion", 2));

            var mat1 = _biblioteca.Materiales.Todos()[0];
            _biblioteca.RealizarPrestamo("Ana Pérez", mat1, DateTime.Today.AddDays(-12));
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
            var matActual = cmbMateriales.SelectedItem as Material;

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
                Prestatario = p.NombrePrestatario,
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
            lblResumen.Text = $"Préstamos abiertos: {activos} | Total multas acumuladas: {_biblioteca.TotalMultasAcumuladas.FormatoRD()}";
        }

        #endregion

        #region Acciones de Préstamos y Formularios

        private void btnPrestar_Click(object? sender, EventArgs e)
        {
            try
            {
                string prestatario = txtPrestatario.Text.Trim();
                if (string.IsNullOrWhiteSpace(prestatario))
                {
                    MessageBox.Show("Ingresa el nombre del prestatario.", "Dato requerido",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPrestatario.Focus();
                    return;
                }

                if (!EsTextoSinNumeros(prestatario))
                {
                    MessageBox.Show("El nombre del prestatario no puede contener números.", "Nombre inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrestatario.Focus();
                    return;
                }

                if (cmbMateriales.SelectedItem is not Material mat)
                {
                    MessageBox.Show("Selecciona un material.", "Selección requerida",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _biblioteca.RealizarPrestamo(prestatario, mat, dtpFecha.Value);
                txtPrestatario.Clear();
                GuardarCambiosSeguro();
                RefrescarPantalla();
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

        private void btnReportes_Click(object? sender, EventArgs e)
        {
            using var frm = new FormReporte(_biblioteca, _reporteService, dtpFecha.Value);
            frm.ShowDialog(this);
        }

        #endregion

        #region CRUD Rápido de Materiales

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

            Material material = string.Equals(categoria, "Revista", StringComparison.OrdinalIgnoreCase)
                ? new Revista(codigo, titulo, 1, categoria, ejemplares)
                : new Libro(codigo, titulo, autor, categoria, ejemplares);

            _biblioteca.Materiales.Agregar(material);
            _biblioteca.EmitirAviso("MATERIAL", $"Se agregó el {material.Tipo.ToLower()} '{material.Titulo}' ({material.Codigo}, {material.EjemplaresTotales} disp.).");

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
                string codigoEliminado = mat.Codigo;
                _biblioteca.Materiales.Eliminar(mat);
                _biblioteca.EmitirAviso("MATERIAL ELIMINADO", $"Se eliminó el material con código {codigoEliminado}.");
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
    }
}