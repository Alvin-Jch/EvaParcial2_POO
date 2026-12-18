using EvaParcial2_POO.Datos.Entidades;
using EvaParcial2_POO.Negocio.Clientes;
using EvaParcial2_POO.Negocio.Contratos;
using EvaParcial2_POO.Negocio.Vehiculos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EvaParcial2_POO.Presentacion
{
    public partial class FrmContratos : Form
    {
        private readonly ContratoServicio contratoServicio = new ContratoServicio();
        private readonly ClienteServicios clienteServicio = new ClienteServicios();
        private readonly VehiculoServicios vehiculoServicio = new VehiculoServicios();

        private int idContratoSeleccionado = 0;

        public FrmContratos()
        {
            InitializeComponent();

            dtpFechaFin.MinDate = dtpFechaInicio.Value.Date;

            dtpFechaInicio.ValueChanged += (s, e) =>
            {
                dtpFechaFin.MinDate = dtpFechaInicio.Value.Date;

                if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
                    dtpFechaFin.Value = dtpFechaInicio.Value.Date;
            };

            btnNuevo.Click += btnNuevo_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            dgvContratos.CellClick += dgvContratos_CellClick;

            CargarCombos();
            CargarContratos();
        }

        private void CargarCombos()
        {
            var clientes = clienteServicio.Listar()
                .Where(c => c.Estado == "ACTIVO")
                .Select(c => new
                {
                    c.IdCliente,
                    NombreCompleto = c.Nombres + " " + c.Apellidos
                })
                .ToList();

            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "NombreCompleto";
            cmbCliente.ValueMember = "IdCliente";

            var vehiculos = vehiculoServicio.Listar()
                .Select(v => new
                {
                    v.IdVehiculo,
                    Descripcion = v.Placa + " - " + v.Marca + " " + v.Modelo
                })
                .ToList();

            cmbVehiculo.DataSource = vehiculos;
            cmbVehiculo.DisplayMember = "Descripcion";
            cmbVehiculo.ValueMember = "IdVehiculo";
        }

        private void CargarContratos()
        {
            dgvContratos.DataSource = contratoServicio.Listar()
                .Select(c => new
                {
                    c.IdContrato,
                    Cliente = c.IdClienteNavigation.Nombres + " " +
                              c.IdClienteNavigation.Apellidos,
                    Vehiculo = c.IdVehiculoNavigation.Placa,
                    c.FechaInicio,
                    c.FechaFin,
                    c.PrecioPorDia,
                    c.Total,
                    c.Estado
                })
                .ToList();
        }

        private void LimpiarCampos()
        {
            idContratoSeleccionado = 0;

            if (cmbCliente.Items.Count > 0)
                cmbCliente.SelectedIndex = 0;

            if (cmbVehiculo.Items.Count > 0)
                cmbVehiculo.SelectedIndex = 0;

            dtpFechaInicio.Value = DateTime.Today;
            dtpFechaFin.Value = DateTime.Today;

            cmbEstado.SelectedIndex = 0;

            dgvContratos.ClearSelection();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null ||
    cmbVehiculo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente y un vehiculo.");
                return;
            }

            if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser anterior a la inicial.");
                return;
            }
            if (cmbCliente.SelectedValue == null ||
                cmbVehiculo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente y un vehiculo.");
                return;
            }

            Contrato contrato = new Contrato
            {
                IdCliente = Convert.ToInt32(cmbCliente.SelectedValue),
                IdVehiculo = Convert.ToInt32(cmbVehiculo.SelectedValue),
                FechaInicio = DateOnly.FromDateTime(dtpFechaInicio.Value),
                FechaFin = DateOnly.FromDateTime(dtpFechaFin.Value),
                Estado = "PENDIENTE"
            };

            string mensaje = contratoServicio.Registrar(contrato);

            MessageBox.Show(mensaje);

            if (mensaje.Contains("correctamente"))
            {
                CargarContratos();
                LimpiarCampos();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null ||
    cmbVehiculo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente y un vehiculo.");
                return;
            }

            if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                MessageBox.Show("La fecha final no puede ser anterior a la inicial.");
                return;
            }
            if (idContratoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un contrato de la tabla.");
                return;
            }

            if (cmbCliente.SelectedValue == null ||
                cmbVehiculo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente y un vehiculo.");
                return;
            }

            Contrato contrato = new Contrato
            {
                IdContrato = idContratoSeleccionado,
                IdCliente = Convert.ToInt32(cmbCliente.SelectedValue),
                IdVehiculo = Convert.ToInt32(cmbVehiculo.SelectedValue),
                FechaInicio = DateOnly.FromDateTime(dtpFechaInicio.Value),
                FechaFin = DateOnly.FromDateTime(dtpFechaFin.Value),
                Estado = cmbEstado.Text
            };

            string mensaje = contratoServicio.Actualizar(contrato);

            MessageBox.Show(mensaje);

            if (mensaje.Contains("correctamente"))
            {
                CargarContratos();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idContratoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un contrato de la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar este contrato?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                string mensaje = contratoServicio.Eliminar(idContratoSeleccionado);

                MessageBox.Show(mensaje);

                if (mensaje.Contains("correctamente"))
                {
                    CargarContratos();
                    LimpiarCampos();
                }
            }
        }

        private void dgvContratos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            idContratoSeleccionado = Convert.ToInt32(
                dgvContratos.Rows[e.RowIndex].Cells["IdContrato"].Value
            );

            Contrato contrato = contratoServicio.ConsultarPorId(idContratoSeleccionado);

            if (contrato == null)
                return;

            cmbCliente.SelectedValue = contrato.IdCliente;
            cmbVehiculo.SelectedValue = contrato.IdVehiculo;

            dtpFechaInicio.Value = contrato.FechaInicio.ToDateTime(TimeOnly.MinValue);
            dtpFechaFin.Value = contrato.FechaFin.ToDateTime(TimeOnly.MinValue);

            cmbEstado.Text = contrato.Estado;
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {

        }
    }
}
