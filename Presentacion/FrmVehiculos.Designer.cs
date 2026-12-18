namespace EvaParcial2_POO.Presentacion
{
    partial class FrmVehiculos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblPlaca = new Label();
            lblMarca = new Label();
            lblModelo = new Label();
            lblAnio = new Label();
            lblColor = new Label();
            lblPrecio = new Label();
            lblEstado = new Label();
            txtPlaca = new TextBox();
            txtMarca = new TextBox();
            txtModelo = new TextBox();
            txtAnio = new TextBox();
            txtColor = new TextBox();
            txtPrecio = new TextBox();
            cmbEstado = new ComboBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dgvVehiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(34, 27);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(327, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "👥 Gestion de Vehiculos";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Location = new Point(34, 107);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(47, 20);
            lblPlaca.TabIndex = 1;
            lblPlaca.Text = "Placa:";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(34, 167);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(53, 20);
            lblMarca.TabIndex = 2;
            lblMarca.Text = "Marca:";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(34, 227);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(64, 20);
            lblModelo.TabIndex = 3;
            lblModelo.Text = "Modelo:";
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Location = new Point(457, 107);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(39, 20);
            lblAnio.TabIndex = 4;
            lblAnio.Text = "Año:";
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Location = new Point(457, 167);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(48, 20);
            lblColor.TabIndex = 5;
            lblColor.Text = "Color:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(457, 227);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(105, 20);
            lblPrecio.TabIndex = 6;
            lblPrecio.Text = "Precio por dia:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(34, 287);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 7;
            lblEstado.Text = "Estado:";
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(137, 103);
            txtPlaca.Margin = new Padding(3, 4, 3, 4);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(262, 27);
            txtPlaca.TabIndex = 8;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(137, 163);
            txtMarca.Margin = new Padding(3, 4, 3, 4);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(262, 27);
            txtMarca.TabIndex = 9;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(137, 223);
            txtModelo.Margin = new Padding(3, 4, 3, 4);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(262, 27);
            txtModelo.TabIndex = 10;
            // 
            // txtAnio
            // 
            txtAnio.Location = new Point(560, 103);
            txtAnio.Margin = new Padding(3, 4, 3, 4);
            txtAnio.Name = "txtAnio";
            txtAnio.Size = new Size(262, 27);
            txtAnio.TabIndex = 11;
            // 
            // txtColor
            // 
            txtColor.Location = new Point(560, 163);
            txtColor.Margin = new Padding(3, 4, 3, 4);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(262, 27);
            txtColor.TabIndex = 12;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(560, 223);
            txtPrecio.Margin = new Padding(3, 4, 3, 4);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(262, 27);
            txtPrecio.TabIndex = 13;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.AddRange(new object[] { "DISPONIBLE", "ALQUILADO" });
            cmbEstado.Location = new Point(137, 283);
            cmbEstado.Margin = new Padding(3, 4, 3, 4);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(262, 28);
            cmbEstado.TabIndex = 14;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.White;
            btnNuevo.Location = new Point(34, 347);
            btnNuevo.Margin = new Padding(3, 4, 3, 4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(114, 47);
            btnNuevo.TabIndex = 15;
            btnNuevo.Text = "+ Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(160, 347);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(114, 47);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.White;
            btnActualizar.Location = new Point(286, 347);
            btnActualizar.Margin = new Padding(3, 4, 3, 4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(114, 47);
            btnActualizar.TabIndex = 17;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(254, 242, 242);
            btnEliminar.ForeColor = Color.Red;
            btnEliminar.Location = new Point(411, 347);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(114, 47);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.ColumnHeadersHeight = 29;
            dgvVehiculos.Location = new Point(34, 427);
            dgvVehiculos.Margin = new Padding(3, 4, 3, 4);
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.RowHeadersWidth = 51;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.Size = new Size(789, 307);
            dgvVehiculos.TabIndex = 19;
            // 
            // FrmaVehiulos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(214, 214, 214);
            ClientSize = new Size(871, 787);
            Controls.Add(lblTitulo);
            Controls.Add(lblPlaca);
            Controls.Add(lblMarca);
            Controls.Add(lblModelo);
            Controls.Add(lblAnio);
            Controls.Add(lblColor);
            Controls.Add(lblPrecio);
            Controls.Add(lblEstado);
            Controls.Add(txtPlaca);
            Controls.Add(txtMarca);
            Controls.Add(txtModelo);
            Controls.Add(txtAnio);
            Controls.Add(txtColor);
            Controls.Add(txtPrecio);
            Controls.Add(cmbEstado);
            Controls.Add(btnNuevo);
            Controls.Add(btnGuardar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvVehiculos);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(889, 824);
            Name = "FrmaVehiulos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de Vehiculos";
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblPlaca;
        private Label lblMarca;
        private Label lblModelo;
        private Label lblAnio;
        private Label lblColor;
        private Label lblPrecio;
        private Label lblEstado;
        private TextBox txtPlaca;
        private TextBox txtMarca;
        private TextBox txtModelo;
        private TextBox txtAnio;
        private TextBox txtColor;
        private TextBox txtPrecio;
        private ComboBox cmbEstado;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvVehiculos;
    }
}