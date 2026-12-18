namespace EvaParcial2_POO.Presentacion
{
    partial class FrmReportes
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
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            btnConsultar = new Button();
            btnCerrar = new Button();
            dgvContratos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvContratos).BeginInit();
            SuspendLayout();

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(230, 20);
            lblTitulo.Text = "Reporte de Contratos por Cliente";

            // lblCliente
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(35, 85);
            lblCliente.Text = "Seleccionar cliente:";

            // cmbCliente
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.Location = new Point(170, 82);
            cmbCliente.Size = new Size(300, 23);

            // btnConsultar
            btnConsultar.Location = new Point(490, 80);
            btnConsultar.Size = new Size(110, 30);
            btnConsultar.Text = "Consultar";

            // dgvContratos
            dgvContratos.Location = new Point(35, 140);
            dgvContratos.Size = new Size(690, 300);
            dgvContratos.ReadOnly = true;
            dgvContratos.AllowUserToAddRows = false;
            dgvContratos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContratos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContratos.MultiSelect = false;

            // btnCerrar
            btnCerrar.Location = new Point(615, 460);
            btnCerrar.Size = new Size(110, 30);
            btnCerrar.Text = "Cerrar";

            // FrmReporteContratos
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 520);
            Controls.Add(lblTitulo);
            Controls.Add(lblCliente);
            Controls.Add(cmbCliente);
            Controls.Add(btnConsultar);
            Controls.Add(dgvContratos);
            Controls.Add(btnCerrar);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reporte de Contratos por Cliente";
            ((System.ComponentModel.ISupportInitialize)dgvContratos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblCliente;
        private ComboBox cmbCliente;
        private Button btnConsultar;
        private Button btnCerrar;
        private DataGridView dgvContratos;
    }
}