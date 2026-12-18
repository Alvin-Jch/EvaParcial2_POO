using EvaParcial2_POO.Datos.Entidades;
using EvaParcial2_POO.Negocio.Clientes;

namespace EvaParcial2_POO
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteServicios servicio = new ClienteServicios();

        private int idClienteSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();

            btnNuevo.Click += btnNuevo_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            dgvClientes.CellClick += dgvClientes_CellClick;
            txtCedula.KeyPress += SoloNumeros_KeyPress;
            txtTelefono.KeyPress += SoloNumeros_KeyPress;

            txtNombres.KeyPress += SoloLetras_KeyPress;
            txtApellidos.KeyPress += SoloLetras_KeyPress;

            CargarClientes();
        }
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsLetter(e.KeyChar) &&
                e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
        private void CargarClientes()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = servicio.Listar();

            if (dgvClientes.Columns["Contratos"] != null)
                dgvClientes.Columns["Contratos"].Visible = false;
        }

        private void LimpiarCampos()
        {
            txtCedula.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();

            idClienteSeleccionado = 0;
            dgvClientes.ClearSelection();
            txtCedula.Focus();
        }

        private void btnNuevo_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    txtCorreo.Text,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Ingrese un correo valido.");
                txtCorreo.Focus();
                return;
            }

            Cliente cliente = new Cliente
            {
                Cedula = txtCedula.Text.Trim(),
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Estado = "ACTIVO"
            };

            string mensaje = servicio.Registrar(cliente);

            MessageBox.Show(mensaje);

            if (mensaje == "Cliente registrado correctamente.")
            {
                CargarClientes();
                LimpiarCampos();
            }
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) &&
                !System.Text.RegularExpressions.Regex.IsMatch(
                    txtCorreo.Text,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Ingrese un correo valido.");
                txtCorreo.Focus();
                return;
            }

            Cliente? cliente = servicio.ConsultarPorId(idClienteSeleccionado);

            if (cliente == null)
            {
                MessageBox.Show("El cliente no existe.");
                return;
            }

            cliente.Cedula = txtCedula.Text.Trim();
            cliente.Nombres = txtNombres.Text.Trim();
            cliente.Apellidos = txtApellidos.Text.Trim();
            cliente.Telefono = txtTelefono.Text.Trim();
            cliente.Correo = txtCorreo.Text.Trim();
            cliente.Direccion = txtDireccion.Text.Trim();

            string mensaje = servicio.Actualizar(cliente);

            MessageBox.Show(mensaje);

            if (mensaje == "Cliente actualizado correctamente.")
            {
                CargarClientes();
                LimpiarCampos();
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar este cliente?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                string mensaje = servicio.Eliminar(idClienteSeleccionado);

                MessageBox.Show(mensaje);

                if (mensaje == "Cliente eliminado correctamente.")
                {
                    CargarClientes();
                    LimpiarCampos();
                }
            }
        }

        private void dgvClientes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Cliente cliente = (Cliente)dgvClientes.Rows[e.RowIndex].DataBoundItem;

            idClienteSeleccionado = cliente.IdCliente;

            txtCedula.Text = cliente.Cedula;
            txtNombres.Text = cliente.Nombres;
            txtApellidos.Text = cliente.Apellidos;
            txtTelefono.Text = cliente.Telefono;
            txtCorreo.Text = cliente.Correo;
            txtDireccion.Text = cliente.Direccion;
        }
    }
}
