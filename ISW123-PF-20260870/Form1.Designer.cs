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
            btnPrestar = new Button();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            cmbMateriales = new ComboBox();
            lblMateriales = new Label();
            cmbEstudiantes = new ComboBox();
            lblEstudiantes = new Label();
            dgvPrestamos = new DataGridView();
            grpAvisos = new GroupBox();
            lstAvisos = new ListBox();
            lblResumen = new Label();
            btnEstudiantes = new Button();
            btnReporte = new Button();
            grpOperaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).BeginInit();
            grpAvisos.SuspendLayout();
            SuspendLayout();
            // 
            // grpOperaciones
            // 
            grpOperaciones.Controls.Add(btnDevolver);
            grpOperaciones.Controls.Add(btnPrestar);
            grpOperaciones.Controls.Add(lblFecha);
            grpOperaciones.Controls.Add(dtpFecha);
            grpOperaciones.Controls.Add(cmbMateriales);
            grpOperaciones.Controls.Add(lblMateriales);
            grpOperaciones.Controls.Add(cmbEstudiantes);
            grpOperaciones.Controls.Add(lblEstudiantes);
            grpOperaciones.Location = new Point(12, 12);
            grpOperaciones.Name = "grpOperaciones";
            grpOperaciones.Size = new Size(1020, 125);
            grpOperaciones.TabIndex = 0;
            grpOperaciones.TabStop = false;
            grpOperaciones.Text = "Operaciones de Préstamo y Devolución";
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(911, 74);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(94, 29);
            btnDevolver.TabIndex = 5;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(801, 74);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(94, 29);
            btnPrestar.TabIndex = 4;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(516, 38);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(144, 20);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha de Operacion:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(516, 73);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(261, 27);
            dtpFecha.TabIndex = 3;
            // 
            // cmbMateriales
            // 
            cmbMateriales.FormattingEnabled = true;
            cmbMateriales.Location = new Point(272, 73);
            cmbMateriales.Name = "cmbMateriales";
            cmbMateriales.Size = new Size(209, 28);
            cmbMateriales.TabIndex = 2;
            // 
            // lblMateriales
            // 
            lblMateriales.AutoSize = true;
            lblMateriales.Location = new Point(272, 38);
            lblMateriales.Name = "lblMateriales";
            lblMateriales.Size = new Size(67, 20);
            lblMateriales.TabIndex = 1;
            lblMateriales.Text = "Material:";
            // 
            // cmbEstudiantes
            // 
            cmbEstudiantes.FormattingEnabled = true;
            cmbEstudiantes.Location = new Point(6, 73);
            cmbEstudiantes.Name = "cmbEstudiantes";
            cmbEstudiantes.Size = new Size(240, 28);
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
            // dgvPrestamos
            // 
            dgvPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrestamos.Location = new Point(12, 143);
            dgvPrestamos.Name = "dgvPrestamos";
            dgvPrestamos.RowHeadersWidth = 51;
            dgvPrestamos.Size = new Size(1020, 158);
            dgvPrestamos.TabIndex = 1;
            // 
            // grpAvisos
            // 
            grpAvisos.Controls.Add(lstAvisos);
            grpAvisos.Location = new Point(12, 307);
            grpAvisos.Name = "grpAvisos";
            grpAvisos.Size = new Size(1020, 100);
            grpAvisos.TabIndex = 2;
            grpAvisos.TabStop = false;
            grpAvisos.Text = "Avisos del sistema (eventos)";
            // 
            // lstAvisos
            // 
            lstAvisos.FormattingEnabled = true;
            lstAvisos.Location = new Point(6, 25);
            lstAvisos.Name = "lstAvisos";
            lstAvisos.Size = new Size(1008, 64);
            lstAvisos.TabIndex = 0;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(18, 421);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(50, 20);
            lblResumen.TabIndex = 3;
            lblResumen.Text = "label1";
            // 
            // btnEstudiantes
            // 
            btnEstudiantes.Location = new Point(786, 412);
            btnEstudiantes.Name = "btnEstudiantes";
            btnEstudiantes.Size = new Size(94, 29);
            btnEstudiantes.TabIndex = 4;
            btnEstudiantes.Text = "Estudiantes";
            btnEstudiantes.UseVisualStyleBackColor = true;
            btnEstudiantes.Click += btnEstudiantes_Click;
            // 
            // btnReporte
            // 
            btnReporte.Location = new Point(911, 413);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(94, 29);
            btnReporte.TabIndex = 5;
            btnReporte.Text = "Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReportes_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1044, 450);
            Controls.Add(btnReporte);
            Controls.Add(btnEstudiantes);
            Controls.Add(lblResumen);
            Controls.Add(grpAvisos);
            Controls.Add(dgvPrestamos);
            Controls.Add(grpOperaciones);
            Name = "Form1";
            Text = "Form1";
            grpOperaciones.ResumeLayout(false);
            grpOperaciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrestamos).EndInit();
            grpAvisos.ResumeLayout(false);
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
        private Label lblResumen;
        private Button btnEstudiantes;
        private Button btnReporte;
    }
}