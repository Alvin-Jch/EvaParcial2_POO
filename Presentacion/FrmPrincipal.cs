using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EvaParcial2_POO.Presentacion
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();

            btnClientes.Click += btnClientes_Click;
            btnVehiculos.Click += btnVehiculos_Click;
            btnContratos.Click += btnContratos_Click;
            btnPagos.Click += btnPagos_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new FrmClientes().ShowDialog();
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            new FrmVehiculos().ShowDialog();
        }

        private void btnContratos_Click(object sender, EventArgs e)
        {
            new FrmContratos().ShowDialog();
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            new FrmPagos().ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
             new FrmReportes().ShowDialog();
        }
    }
}