namespace EvaParcial2_POO.Presentacion
{
    partial class FrmPagos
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
            lblContrato = new Label();
            lblFechaPago = new Label();
            lblMonto = new Label();
            lblMetodoPago = new Label();
            lblReferencia = new Label();
            lblEstado = new Label();
            cmbContrato = new ComboBox();
            dtpFechaPago = new DateTimePicker();
            txtMonto = new TextBox();
            cmbMetodoPago = new ComboBox();
            txtReferencia = new TextBox();
            cmbEstado = new ComboBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dgvPagos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(343, 27);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(267, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTION DE PAGOS";
            // 
            // lblContrato
            // 
            lblContrato.AutoSize = true;
            lblContrato.Location = new Point(34, 107);
            lblContrato.Name = "lblContrato";
            lblContrato.Size = new Size(70, 20);
            lblContrato.TabIndex = 1;
            lblContrato.Text = "Contrato:";
            // 
            // lblFechaPago
            // 
            lblFechaPago.AutoSize = true;
            lblFechaPago.Location = new Point(480, 107);
            lblFechaPago.Name = "lblFechaPago";
            lblFechaPago.Size = new Size(110, 20);
            lblFechaPago.TabIndex = 3;
            lblFechaPago.Text = "Fecha de pago:";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(34, 167);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(56, 20);
            lblMonto.TabIndex = 5;
            lblMonto.Text = "Monto:";
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(480, 167);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(125, 20);
            lblMetodoPago.TabIndex = 7;
            lblMetodoPago.Text = "Metodo de pago:";
            // 
            // lblReferencia
            // 
            lblReferencia.AutoSize = true;
            lblReferencia.Location = new Point(34, 227);
            lblReferencia.Name = "lblReferencia";
            lblReferencia.Size = new Size(82, 20);
            lblReferencia.TabIndex = 9;
            lblReferencia.Text = "Referencia:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(480, 227);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 11;
            lblEstado.Text = "Estado:";
            // 
            // cmbContrato
            // 
            cmbContrato.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContrato.Location = new Point(160, 101);
            cmbContrato.Margin = new Padding(3, 4, 3, 4);
            cmbContrato.Name = "cmbContrato";
            cmbContrato.Size = new Size(285, 28);
            cmbContrato.TabIndex = 2;
            // 
            // dtpFechaPago
            // 
            dtpFechaPago.Format = DateTimePickerFormat.Short;
            dtpFechaPago.Location = new Point(617, 101);
            dtpFechaPago.Margin = new Padding(3, 4, 3, 4);
            dtpFechaPago.Name = "dtpFechaPago";
            dtpFechaPago.Size = new Size(194, 27);
            dtpFechaPago.TabIndex = 4;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(160, 161);
            txtMonto.Margin = new Padding(3, 4, 3, 4);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(285, 27);
            txtMonto.TabIndex = 6;
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.Items.AddRange(new object[] { "EFECTIVO", "TRANSFERENCIA", "TARJETA" });
            cmbMetodoPago.Location = new Point(617, 161);
            cmbMetodoPago.Margin = new Padding(3, 4, 3, 4);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(194, 28);
            cmbMetodoPago.TabIndex = 8;
            // 
            // txtReferencia
            // 
            txtReferencia.Location = new Point(160, 221);
            txtReferencia.Margin = new Padding(3, 4, 3, 4);
            txtReferencia.Name = "txtReferencia";
            txtReferencia.Size = new Size(285, 27);
            txtReferencia.TabIndex = 10;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.AddRange(new object[] { "PAGADO", "ANULADO" });
            cmbEstado.Location = new Point(617, 221);
            cmbEstado.Margin = new Padding(3, 4, 3, 4);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(194, 28);
            cmbEstado.TabIndex = 12;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(34, 287);
            btnNuevo.Margin = new Padding(3, 4, 3, 4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(114, 43);
            btnNuevo.TabIndex = 13;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(160, 287);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(114, 43);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "💾 Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(286, 287);
            btnActualizar.Margin = new Padding(3, 4, 3, 4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(114, 43);
            btnActualizar.TabIndex = 15;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(254, 242, 242);
            btnEliminar.ForeColor = Color.Red;
            btnEliminar.Location = new Point(411, 287);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(114, 43);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // dgvPagos
            // 
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.AllowUserToDeleteRows = false;
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Location = new Point(34, 360);
            dgvPagos.Margin = new Padding(3, 4, 3, 4);
            dgvPagos.MultiSelect = false;
            dgvPagos.Name = "dgvPagos";
            dgvPagos.ReadOnly = true;
            dgvPagos.RowHeadersWidth = 51;
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.Size = new Size(777, 333);
            dgvPagos.TabIndex = 17;
            // 
            // FrmPagos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(214, 214, 214);
            ClientSize = new Size(871, 733);
            Controls.Add(lblTitulo);
            Controls.Add(lblContrato);
            Controls.Add(cmbContrato);
            Controls.Add(lblFechaPago);
            Controls.Add(dtpFechaPago);
            Controls.Add(lblMonto);
            Controls.Add(txtMonto);
            Controls.Add(lblMetodoPago);
            Controls.Add(cmbMetodoPago);
            Controls.Add(lblReferencia);
            Controls.Add(txtReferencia);
            Controls.Add(lblEstado);
            Controls.Add(cmbEstado);
            Controls.Add(btnNuevo);
            Controls.Add(btnGuardar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvPagos);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(889, 771);
            Name = "FrmPagos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de Pagos";
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblContrato;
        private Label lblFechaPago;
        private Label lblMonto;
        private Label lblMetodoPago;
        private Label lblReferencia;
        private Label lblEstado;
        private ComboBox cmbContrato;
        private DateTimePicker dtpFechaPago;
        private TextBox txtMonto;
        private ComboBox cmbMetodoPago;
        private TextBox txtReferencia;
        private ComboBox cmbEstado;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvPagos;
    }
}