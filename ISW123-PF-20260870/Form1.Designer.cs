namespace BibliotecaEscolar
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            grpOperaciones = new GroupBox();
            btnDevolver = new Button();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            cmbMateriales = new ComboBox();
            lblMateriales = new Label();
            btnPrestar = new Button();
            cmbEstudiantes = new ComboBox();
            lblEstudiantes = new Label();
            btnAgregarEstudiante = new Button();
            btnAgregarMaterial = new Button();
            dgvPrestamos = new DataGridView();
            grpAvisos = new GroupBox();
            lstAvisos = new ListBox();
            btnEstudiantes = new Button();
            btnReporte = new Button();
            grpAgregarLibro = new GroupBox();
            btnEliminarMaterial = new Button();
            numEjemplares = new DomainUpDown();
            lblEjemplares = new Label();
            cmbCategoria = new ComboBox();
            lblCategoria = new Label();
            txtAutor = new TextBox();
            lblAutor = new Label();
            txtTitulo = new TextBox();
            lblTitulo = new Label();
            txtCodigo = new TextBox();
            lblCodigo = new Label();
            grpAgregarEstudiante = new GroupBox();
            btnEliminarEstudiante = new Button();
            txtCurso = new TextBox();
            lblCurso = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            txtMatricula = new TextBox();
            lblMatricula = new Label();
            lblResumen = new Label();
            grpOperaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).BeginInit();
            grpAvisos.SuspendLayout();
            grpAgregarLibro.SuspendLayout();
            grpAgregarEstudiante.SuspendLayout();
            SuspendLayout();
            // 
            // grpOperaciones
            // 
            grpOperaciones.BackColor = SystemColors.Control;
            grpOperaciones.Controls.Add(btnDevolver);
            grpOperaciones.Controls.Add(lblFecha);
            grpOperaciones.Controls.Add(dtpFecha);
            grpOperaciones.Controls.Add(cmbMateriales);
            grpOperaciones.Controls.Add(lblMateriales);
            grpOperaciones.Controls.Add(btnPrestar);
            grpOperaciones.Controls.Add(cmbEstudiantes);
            grpOperaciones.Controls.Add(lblEstudiantes);
            grpOperaciones.Location = new Point(12, 12);
            grpOperaciones.Name = "grpOperaciones";
            grpOperaciones.Size = new Size(1131, 138);
            grpOperaciones.TabIndex = 0;
            grpOperaciones.TabStop = false;
            grpOperaciones.Text = "Operaciones de Préstamo y Devolución";
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(965, 94);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(94, 29);
            btnDevolver.TabIndex = 5;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(776, 35);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(846, 33);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(247, 27);
            dtpFecha.TabIndex = 3;
            // 
            // cmbMateriales
            // 
            cmbMateriales.FormattingEnabled = true;
            cmbMateriales.Location = new Point(469, 35);
            cmbMateriales.Name = "cmbMateriales";
            cmbMateriales.Size = new Size(269, 28);
            cmbMateriales.TabIndex = 2;
            // 
            // lblMateriales
            // 
            lblMateriales.AutoSize = true;
            lblMateriales.Location = new Point(396, 41);
            lblMateriales.Name = "lblMateriales";
            lblMateriales.Size = new Size(67, 20);
            lblMateriales.TabIndex = 1;
            lblMateriales.Text = "Material:";
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(807, 94);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(94, 29);
            btnPrestar.TabIndex = 4;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // cmbEstudiantes
            // 
            cmbEstudiantes.FormattingEnabled = true;
            cmbEstudiantes.Location = new Point(93, 38);
            cmbEstudiantes.Name = "cmbEstudiantes";
            cmbEstudiantes.Size = new Size(269, 28);
            cmbEstudiantes.TabIndex = 1;
            // 
            // lblEstudiantes
            // 
            lblEstudiantes.AutoSize = true;
            lblEstudiantes.Location = new Point(6, 38);
            lblEstudiantes.Name = "lblEstudiantes";
            lblEstudiantes.Size = new Size(81, 20);
            lblEstudiantes.TabIndex = 0;
            lblEstudiantes.Text = "Estudiante:";
            // 
            // btnAgregarEstudiante
            // 
            btnAgregarEstudiante.Location = new Point(12, 168);
            btnAgregarEstudiante.Name = "btnAgregarEstudiante";
            btnAgregarEstudiante.Size = new Size(163, 29);
            btnAgregarEstudiante.TabIndex = 7;
            btnAgregarEstudiante.Text = "Agregar Estudiante";
            btnAgregarEstudiante.UseVisualStyleBackColor = true;
            btnAgregarEstudiante.Click += btnAgregarEstudiante_Click;
            // 
            // btnAgregarMaterial
            // 
            btnAgregarMaterial.Location = new Point(32, 241);
            btnAgregarMaterial.Name = "btnAgregarMaterial";
            btnAgregarMaterial.Size = new Size(143, 29);
            btnAgregarMaterial.TabIndex = 6;
            btnAgregarMaterial.Text = "Agregar Material";
            btnAgregarMaterial.UseVisualStyleBackColor = true;
            btnAgregarMaterial.Click += btnAgregarMaterial_Click;
            // 
            // dgvPrestamos
            // 
            dgvPrestamos.BackgroundColor = SystemColors.Control;
            dgvPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamos.Location = new Point(408, 156);
            dgvPrestamos.Name = "dgvPrestamos";
            dgvPrestamos.RowHeadersWidth = 51;
            dgvPrestamos.Size = new Size(735, 300);
            dgvPrestamos.TabIndex = 1;
            // 
            // grpAvisos
            // 
            grpAvisos.BackColor = SystemColors.Control;
            grpAvisos.Controls.Add(lstAvisos);
            grpAvisos.Location = new Point(408, 462);
            grpAvisos.Name = "grpAvisos";
            grpAvisos.Size = new Size(726, 111);
            grpAvisos.TabIndex = 2;
            grpAvisos.TabStop = false;
            grpAvisos.Text = "Avisos del sistema (eventos)";
            // 
            // lstAvisos
            // 
            lstAvisos.BackColor = SystemColors.Info;
            lstAvisos.FormattingEnabled = true;
            lstAvisos.Location = new Point(6, 21);
            lstAvisos.Name = "lstAvisos";
            lstAvisos.Size = new Size(714, 84);
            lstAvisos.TabIndex = 0;
            // 
            // btnEstudiantes
            // 
            btnEstudiantes.Location = new Point(842, 674);
            btnEstudiantes.Name = "btnEstudiantes";
            btnEstudiantes.Size = new Size(94, 29);
            btnEstudiantes.TabIndex = 4;
            btnEstudiantes.Text = "Estudiantes";
            btnEstudiantes.UseVisualStyleBackColor = true;
            btnEstudiantes.Click += btnEstudiantes_Click;
            // 
            // btnReporte
            // 
            btnReporte.Location = new Point(997, 674);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(94, 29);
            btnReporte.TabIndex = 5;
            btnReporte.Text = "Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReportes_Click;
            // 
            // grpAgregarLibro
            // 
            grpAgregarLibro.BackColor = SystemColors.Control;
            grpAgregarLibro.Controls.Add(btnEliminarMaterial);
            grpAgregarLibro.Controls.Add(numEjemplares);
            grpAgregarLibro.Controls.Add(btnAgregarMaterial);
            grpAgregarLibro.Controls.Add(lblEjemplares);
            grpAgregarLibro.Controls.Add(cmbCategoria);
            grpAgregarLibro.Controls.Add(lblCategoria);
            grpAgregarLibro.Controls.Add(txtAutor);
            grpAgregarLibro.Controls.Add(lblAutor);
            grpAgregarLibro.Controls.Add(txtTitulo);
            grpAgregarLibro.Controls.Add(lblTitulo);
            grpAgregarLibro.Controls.Add(txtCodigo);
            grpAgregarLibro.Controls.Add(lblCodigo);
            grpAgregarLibro.Location = new Point(12, 156);
            grpAgregarLibro.Name = "grpAgregarLibro";
            grpAgregarLibro.Size = new Size(385, 290);
            grpAgregarLibro.TabIndex = 6;
            grpAgregarLibro.TabStop = false;
            grpAgregarLibro.Text = "Agregar Libro / Material";
            // 
            // btnEliminarMaterial
            // 
            btnEliminarMaterial.Location = new Point(223, 241);
            btnEliminarMaterial.Name = "btnEliminarMaterial";
            btnEliminarMaterial.Size = new Size(134, 29);
            btnEliminarMaterial.TabIndex = 9;
            btnEliminarMaterial.Text = "Eliminar Material";
            btnEliminarMaterial.UseVisualStyleBackColor = true;
            btnEliminarMaterial.Click += btnEliminarMaterial_Click;
            // 
            // numEjemplares
            // 
            numEjemplares.Location = new Point(97, 198);
            numEjemplares.Name = "numEjemplares";
            numEjemplares.Size = new Size(65, 27);
            numEjemplares.TabIndex = 7;
            numEjemplares.Text = "3";
            // 
            // lblEjemplares
            // 
            lblEjemplares.AutoSize = true;
            lblEjemplares.Location = new Point(6, 200);
            lblEjemplares.Name = "lblEjemplares";
            lblEjemplares.Size = new Size(85, 20);
            lblEjemplares.TabIndex = 8;
            lblEjemplares.Text = "Ejemplares:";
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(93, 160);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(269, 28);
            cmbCategoria.TabIndex = 7;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(6, 160);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(77, 20);
            lblCategoria.TabIndex = 6;
            lblCategoria.Text = "Categoria:";
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(93, 118);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(264, 27);
            txtAutor.TabIndex = 5;
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Location = new Point(12, 118);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(49, 20);
            lblAutor.TabIndex = 4;
            lblAutor.Text = "Autor:";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(93, 75);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(263, 27);
            txtTitulo.TabIndex = 3;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(12, 78);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(50, 20);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Titulo:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(93, 33);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(261, 27);
            txtCodigo.TabIndex = 1;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(12, 33);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(61, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Codigo:";
            // 
            // grpAgregarEstudiante
            // 
            grpAgregarEstudiante.BackColor = SystemColors.Control;
            grpAgregarEstudiante.Controls.Add(btnEliminarEstudiante);
            grpAgregarEstudiante.Controls.Add(btnAgregarEstudiante);
            grpAgregarEstudiante.Controls.Add(txtCurso);
            grpAgregarEstudiante.Controls.Add(lblCurso);
            grpAgregarEstudiante.Controls.Add(txtNombre);
            grpAgregarEstudiante.Controls.Add(lblNombre);
            grpAgregarEstudiante.Controls.Add(txtMatricula);
            grpAgregarEstudiante.Controls.Add(lblMatricula);
            grpAgregarEstudiante.Location = new Point(12, 452);
            grpAgregarEstudiante.Name = "grpAgregarEstudiante";
            grpAgregarEstudiante.Size = new Size(385, 211);
            grpAgregarEstudiante.TabIndex = 7;
            grpAgregarEstudiante.TabStop = false;
            grpAgregarEstudiante.Text = "Registrar Estudiantes";
            // 
            // btnEliminarEstudiante
            // 
            btnEliminarEstudiante.Location = new Point(211, 168);
            btnEliminarEstudiante.Name = "btnEliminarEstudiante";
            btnEliminarEstudiante.Size = new Size(145, 29);
            btnEliminarEstudiante.TabIndex = 8;
            btnEliminarEstudiante.Text = "Eliminar Estudiante";
            btnEliminarEstudiante.UseVisualStyleBackColor = true;
            btnEliminarEstudiante.Click += btnEliminarEstudiante_Click;
            // 
            // txtCurso
            // 
            txtCurso.Location = new Point(98, 123);
            txtCurso.Name = "txtCurso";
            txtCurso.Size = new Size(230, 27);
            txtCurso.TabIndex = 5;
            // 
            // lblCurso
            // 
            lblCurso.AutoSize = true;
            lblCurso.Location = new Point(6, 123);
            lblCurso.Name = "lblCurso";
            lblCurso.Size = new Size(55, 20);
            lblCurso.TabIndex = 4;
            lblCurso.Text = "Cursos:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(98, 77);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(230, 27);
            txtNombre.TabIndex = 3;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(6, 77);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(98, 36);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(230, 27);
            txtMatricula.TabIndex = 1;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(6, 39);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(74, 20);
            lblMatricula.TabIndex = 0;
            lblMatricula.Text = "Matricula:";
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(408, 591);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(50, 20);
            lblResumen.TabIndex = 8;
            lblResumen.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(1155, 708);
            Controls.Add(lblResumen);
            Controls.Add(grpAgregarEstudiante);
            Controls.Add(grpAgregarLibro);
            Controls.Add(btnReporte);
            Controls.Add(dgvPrestamos);
            Controls.Add(btnEstudiantes);
            Controls.Add(grpAvisos);
            Controls.Add(grpOperaciones);
            Name = "Form1";
            Text = "Biblioteca Escolar";
            TransparencyKey = SystemColors.ActiveCaption;
            grpOperaciones.ResumeLayout(false);
            grpOperaciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).EndInit();
            grpAvisos.ResumeLayout(false);
            grpAgregarLibro.ResumeLayout(false);
            grpAgregarLibro.PerformLayout();
            grpAgregarEstudiante.ResumeLayout(false);
            grpAgregarEstudiante.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpOperaciones;
        private Label lblMateriales;
        private ComboBox cmbEstudiantes;
        private Label lblEstudiantes;
        private DateTimePicker dtpFecha;
        private ComboBox cmbMateriales;
        private Button btnDevolver;
        private Button btnPrestar;
        private Label lblFecha;
        private DataGridView dgvPrestamos;
        private GroupBox grpAvisos;
        private ListBox lstAvisos;
        private Button btnEstudiantes;
        private Button btnReporte;
        private Button btnAgregarMaterial;
        private Button btnAgregarEstudiante;
        private GroupBox grpAgregarLibro;
        private Label lblTitulo;
        private TextBox txtCodigo;
        private Label lblCodigo;
        private ComboBox cmbCategoria;
        private Label lblCategoria;
        private TextBox txtAutor;
        private Label lblAutor;
        private TextBox txtTitulo;
        private Label lblEjemplares;
        private DomainUpDown numEjemplares;
        private GroupBox grpAgregarEstudiante;
        private Label lblNombre;
        private TextBox txtMatricula;
        private Label lblMatricula;
        private TextBox txtCurso;
        private Label lblCurso;
        private TextBox txtNombre;
        private Button btnEliminarMaterial;
        private Label lblResumen;
        private Button btnEliminarEstudiante;
    }
}