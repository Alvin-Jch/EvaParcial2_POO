using EvaParcial2_POO.Negocio.Clientes;
using EvaParcial2_POO.Negocio.Contratos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EvaParcial2_POO.Presentacion
{
    public partial class FrmReportes : Form
    {
        private readonly ClienteServicios clienteServicio = new ClienteServicios();
        private readonly ContratoServicio contratoServicio = new ContratoServicio();

        public FrmReportes()
        {
            InitializeComponent();

            btnConsultar.Click += btnConsultar_Click;
            btnCerrar.Click += btnCerrar_Click;

            CargarClientes();
        }

        private void CargarClientes()
        {
            var clientes = clienteServicio.Listar()
                .Select(c => new
                {
                    c.IdCliente,
                    NombreCompleto = c.Nombres + " " + c.Apellidos
                })
                .ToList();

            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "NombreCompleto";
            cmbCliente.ValueMember = "IdCliente";
            cmbCliente.SelectedIndex = -1;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);

            var contratos = contratoServicio.ListarPorCliente(idCliente)
                .Select(c => new
                {
                    c.IdContrato,
                    Vehiculo = c.IdVehiculoNavigation.Placa + " - " +
                               c.IdVehiculoNavigation.Marca + " " +
                               c.IdVehiculoNavigation.Modelo,
                    c.FechaInicio,
                    c.FechaFin,
                    c.PrecioPorDia,
                    c.Total,
                    c.Estado
                })
                .ToList();

            dgvContratos.DataSource = contratos;

            if (contratos.Count == 0)
                MessageBox.Show("El cliente no tiene contratos registrados.");
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
