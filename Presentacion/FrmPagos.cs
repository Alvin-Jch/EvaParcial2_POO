using EvaParcial2_POO.Datos.Entidades;
using EvaParcial2_POO.Negocio.Contratos;
using EvaParcial2_POO.Negocio.Pagos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EvaParcial2_POO.Presentacion
{
    public partial class FrmPagos : Form
    {
        private readonly PagoServicios pagoServicio = new PagoServicios();
        private readonly ContratoServicio contratoServicio = new ContratoServicio();

        private int idPagoSeleccionado = 0;

        public FrmPagos()
        {
            InitializeComponent();
            txtMonto.KeyPress += NumerosDecimales_KeyPress;

            btnNuevo.Click += btnNuevo_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            dgvPagos.CellClick += dgvPagos_CellClick;

            CargarContratos();
            CargarPagos();
            LimpiarCampos();
        }
        private void NumerosDecimales_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox campo = (TextBox)sender;

            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && campo.Text.Contains('.'))
                e.Handled = true;
        }

        private void CargarContratos()
        {
            var contratos = contratoServicio.Listar()
                .Where(c => c.Estado != "CANCELADO")
                .Select(c => new
                {
                    c.IdContrato,
                    Descripcion = "Contrato #" + c.IdContrato +
                                  " - Total: " + c.Total.ToString("F2")
                })
                .ToList();

            cmbContrato.DataSource = contratos;
            cmbContrato.DisplayMember = "Descripcion";
            cmbContrato.ValueMember = "IdContrato";
        }

        private void CargarPagos()
        {
            dgvPagos.DataSource = pagoServicio.Listar()
                .Select(p => new
                {
                    p.IdPago,
                    p.IdContrato,
                    p.FechaPago,
                    p.Monto,
                    p.MetodoPago,
                    p.Referencia,
                    p.Estado
                })
                .ToList();
        }

        private void LimpiarCampos()
        {
            idPagoSeleccionado = 0;

            if (cmbContrato.Items.Count > 0)
                cmbContrato.SelectedIndex = 0;

            dtpFechaPago.Value = DateTime.Today;
            txtMonto.Clear();
            txtReferencia.Clear();

            if (cmbMetodoPago.Items.Count > 0)
                cmbMetodoPago.SelectedIndex = 0;

            if (cmbEstado.Items.Count > 0)
                cmbEstado.SelectedItem = "PAGADO";

            dgvPagos.ClearSelection();
            txtMonto.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbContrato.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un contrato.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMonto.Text) ||
                !decimal.TryParse(
                    txtMonto.Text,
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto valido y mayor que cero.");
                txtMonto.Focus();
                return;
            }

            if (cmbMetodoPago.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un metodo de pago.");
                return;
            }

            Pago pago = new Pago
            {
                IdContrato = Convert.ToInt32(cmbContrato.SelectedValue),
                FechaPago = dtpFechaPago.Value,
                Monto = monto,
                MetodoPago = cmbMetodoPago.Text,
                Referencia = string.IsNullOrWhiteSpace(txtReferencia.Text)
                    ? null
                    : txtReferencia.Text.Trim(),
                Estado = "PAGADO"
            };

            string mensaje = pagoServicio.Registrar(pago);

            MessageBox.Show(mensaje);

            if (mensaje.Contains("correctamente"))
            {
                CargarPagos();
                LimpiarCampos();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idPagoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un pago de la tabla.");
                return;
            }

            if (cmbContrato.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un contrato.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMonto.Text) ||
                !decimal.TryParse(
                    txtMonto.Text,
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto valido y mayor que cero.");
                txtMonto.Focus();
                return;
            }

            if (cmbMetodoPago.SelectedIndex == -1 ||
                cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el metodo de pago y el estado.");
                return;
            }

            Pago pago = new Pago
            {
                IdPago = idPagoSeleccionado,
                IdContrato = Convert.ToInt32(cmbContrato.SelectedValue),
                FechaPago = dtpFechaPago.Value,
                Monto = monto,
                MetodoPago = cmbMetodoPago.Text,
                Referencia = string.IsNullOrWhiteSpace(txtReferencia.Text)
                    ? null
                    : txtReferencia.Text.Trim(),
                Estado = cmbEstado.Text
            };

            string mensaje = pagoServicio.Actualizar(pago);

            MessageBox.Show(mensaje);

            if (mensaje.Contains("correctamente"))
            {
                CargarPagos();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idPagoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un pago de la tabla.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar este pago?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                string mensaje = pagoServicio.Eliminar(idPagoSeleccionado);

                MessageBox.Show(mensaje);

                if (mensaje.Contains("correctamente"))
                {
                    CargarPagos();
                    LimpiarCampos();
                }
            }
        }

        private void dgvPagos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            idPagoSeleccionado = Convert.ToInt32(
                dgvPagos.Rows[e.RowIndex].Cells["IdPago"].Value
            );

            Pago pago = pagoServicio.ConsultarPorId(idPagoSeleccionado);

            if (pago == null)
                return;

            cmbContrato.SelectedValue = pago.IdContrato;
            dtpFechaPago.Value = pago.FechaPago;
            txtMonto.Text = pago.Monto.ToString();
            cmbMetodoPago.Text = pago.MetodoPago;
            txtReferencia.Text = pago.Referencia ?? "";
            cmbEstado.Text = pago.Estado;
        }
    }
}
