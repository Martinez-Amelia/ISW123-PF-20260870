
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

      

        private void RefrescarPantalla()
        {
            throw new NotImplementedException();
        }

        private void SuscribirEventos()
        {
            throw new NotImplementedException();
        }
    }
}