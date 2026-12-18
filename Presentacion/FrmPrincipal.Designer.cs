namespace EvaParcial2_POO.Presentacion
{
    partial class FrmPrincipal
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
            btnClientes = new Button();
            btnVehiculos = new Button();
            btnContratos = new Button();
            btnPagos = new Button();
            btnSalir = new Button();
            btnReportes = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(12, 48);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(494, 41);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "SISTEMA DE ALQUILER DE AUTOS";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(242, 254, 242);
            btnClientes.ForeColor = Color.FromArgb(0, 192, 0);
            btnClientes.Location = new Point(116, 122);
            btnClientes.Margin = new Padding(3, 4, 3, 4);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(251, 60);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "Gestionar Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            // 
            // btnVehiculos
            // 
            btnVehiculos.BackColor = Color.FromArgb(242, 254, 242);
            btnVehiculos.ForeColor = Color.FromArgb(0, 192, 0);
            btnVehiculos.Location = new Point(116, 209);
            btnVehiculos.Margin = new Padding(3, 4, 3, 4);
            btnVehiculos.Name = "btnVehiculos";
            btnVehiculos.Size = new Size(251, 60);
            btnVehiculos.TabIndex = 2;
            btnVehiculos.Text = "Gestionar Vehiculos";
            btnVehiculos.UseVisualStyleBackColor = false;
            // 
            // btnContratos
            // 
            btnContratos.BackColor = Color.FromArgb(242, 254, 242);
            btnContratos.ForeColor = Color.FromArgb(0, 192, 0);
            btnContratos.Location = new Point(116, 295);
            btnContratos.Margin = new Padding(3, 4, 3, 4);
            btnContratos.Name = "btnContratos";
            btnContratos.Size = new Size(251, 60);
            btnContratos.TabIndex = 3;
            btnContratos.Text = "Gestionar Contratos";
            btnContratos.UseVisualStyleBackColor = false;
            // 
            // btnPagos
            // 
            btnPagos.BackColor = Color.FromArgb(242, 254, 242);
            btnPagos.ForeColor = Color.FromArgb(0, 192, 0);
            btnPagos.Location = new Point(116, 382);
            btnPagos.Margin = new Padding(3, 4, 3, 4);
            btnPagos.Name = "btnPagos";
            btnPagos.Size = new Size(251, 60);
            btnPagos.TabIndex = 4;
            btnPagos.Text = "Gestionar Pagos";
            btnPagos.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(254, 242, 242);
            btnSalir.ForeColor = Color.Red;
            btnSalir.Location = new Point(177, 565);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(114, 47);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(242, 254, 242);
            btnReportes.ForeColor = Color.FromArgb(0, 192, 0);
            btnReportes.Location = new Point(116, 464);
            btnReportes.Margin = new Padding(3, 4, 3, 4);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(251, 60);
            btnReportes.TabIndex = 6;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 654);
            Controls.Add(btnReportes);
            Controls.Add(lblTitulo);
            Controls.Add(btnClientes);
            Controls.Add(btnVehiculos);
            Controls.Add(btnContratos);
            Controls.Add(btnPagos);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Alquiler de Autos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnClientes;
        private Button btnVehiculos;
        private Button btnContratos;
        private Button btnPagos;
        private Button btnSalir;
        private Button btnReportes;
    }
}