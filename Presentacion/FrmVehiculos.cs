using EvaParcial2_POO.Datos.Entidades;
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
    public partial class FrmVehiculos : Form
    {
        private readonly VehiculoServicios servicio = new VehiculoServicios();

        private int idVehiculoSeleccionado = 0;

        public FrmVehiculos()
        {
            InitializeComponent();

            btnNuevo.Click += btnNuevo_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            dgvVehiculos.CellClick += dgvVehiculos_CellClick;
            txtAnio.KeyPress += SoloNumeros_KeyPress;
            txtPrecio.KeyPress += NumerosDecimales_KeyPress;

            CargarVehiculos();
        }
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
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
        private void CargarVehiculos()
        {
            dgvVehiculos.DataSource = null;
            dgvVehiculos.DataSource = servicio.Listar();

            if (dgvVehiculos.Columns["Contratos"] != null)
                dgvVehiculos.Columns["Contratos"].Visible = false;
        }

        private void LimpiarCampos()
        {
            txtPlaca.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtAnio.Clear();
            txtColor.Clear();
            txtPrecio.Clear();

            cmbEstado.SelectedIndex = 0;

            idVehiculoSeleccionado = 0;
            dgvVehiculos.ClearSelection();
            txtPlaca.Focus();
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtAnio.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Complete los campos obligatorios.");
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int anio) ||
                anio < 1900 || anio > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Ingrese un anio valido.");
                txtAnio.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio valido y mayor que cero.");
                txtPrecio.Focus();
                return;
            }

            if (cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el estado del vehiculo.");
                return;
            }

            Vehiculo vehiculo = new Vehiculo
            {
                Placa = txtPlaca.Text.Trim(),
                Marca = txtMarca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                Anio = anio,
                Color = txtColor.Text.Trim(),
                PrecioPorDia = precio,
                Estado = cmbEstado.Text
            };

            string mensaje = servicio.Registrar(vehiculo);

            MessageBox.Show(mensaje);

            if (mensaje == "Vehiculo registrado correctamente.")
            {
                CargarVehiculos();
                LimpiarCampos();
            }
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (idVehiculoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un vehiculo.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtAnio.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Complete los campos obligatorios.");
                return;
            }

            if (!int.TryParse(txtAnio.Text, out int anio) ||
                anio < 1900 || anio > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Ingrese un anio valido.");
                txtAnio.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio valido y mayor que cero.");
                txtPrecio.Focus();
                return;
            }

            if (cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el estado del vehiculo.");
                return;
            }

            Vehiculo? vehiculo = servicio.ConsultarPorId(idVehiculoSeleccionado);

            if (vehiculo == null)
            {
                MessageBox.Show("El vehiculo no existe.");
                return;
            }

            vehiculo.Placa = txtPlaca.Text.Trim();
            vehiculo.Marca = txtMarca.Text.Trim();
            vehiculo.Modelo = txtModelo.Text.Trim();
            vehiculo.Anio = anio;
            vehiculo.Color = txtColor.Text.Trim();
            vehiculo.PrecioPorDia = precio;
            vehiculo.Estado = cmbEstado.Text;

            string mensaje = servicio.Actualizar(vehiculo);

            MessageBox.Show(mensaje);

            if (mensaje == "Vehiculo actualizado correctamente.")
            {
                CargarVehiculos();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (idVehiculoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un vehiculo.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar este vehiculo?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                string mensaje = servicio.Eliminar(idVehiculoSeleccionado);

                MessageBox.Show(mensaje);

                if (mensaje == "Vehiculo eliminado correctamente.")
                {
                    CargarVehiculos();
                    LimpiarCampos();
                }
            }
        }

        private void dgvVehiculos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Vehiculo vehiculo = (Vehiculo)dgvVehiculos.Rows[e.RowIndex].DataBoundItem;

            idVehiculoSeleccionado = vehiculo.IdVehiculo;

            txtPlaca.Text = vehiculo.Placa;
            txtMarca.Text = vehiculo.Marca;
            txtModelo.Text = vehiculo.Modelo;
            txtAnio.Text = vehiculo.Anio.ToString();
            txtColor.Text = vehiculo.Color;
            txtPrecio.Text = vehiculo.PrecioPorDia.ToString();
            cmbEstado.Text = vehiculo.Estado;
        }
    }
}
