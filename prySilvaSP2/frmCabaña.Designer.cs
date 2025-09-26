namespace prySilvaSP2
{
    partial class frmCabaña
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
            gbTipo = new GroupBox();
            txtDias = new TextBox();
            lblDias = new Label();
            cmbPersonas = new ComboBox();
            lblPersonas = new Label();
            cmbTipo = new ComboBox();
            lblTipo = new Label();
            gbAdicionales = new GroupBox();
            chkTelevisor = new CheckBox();
            chkHeladera = new CheckBox();
            chkCocina = new CheckBox();
            gbPago = new GroupBox();
            cmbTarjeta = new ComboBox();
            lblTarjeta = new Label();
            optTarjeta = new RadioButton();
            optEfectivo = new RadioButton();
            gbTitular = new GroupBox();
            txtTelefonos = new TextBox();
            txtNombre = new TextBox();
            lblTelefonos = new Label();
            lblNombre = new Label();
            cmdAceptar = new Button();
            gbTipo.SuspendLayout();
            gbAdicionales.SuspendLayout();
            gbPago.SuspendLayout();
            gbTitular.SuspendLayout();
            SuspendLayout();
            // 
            // gbTipo
            // 
            gbTipo.Controls.Add(txtDias);
            gbTipo.Controls.Add(lblDias);
            gbTipo.Controls.Add(cmbPersonas);
            gbTipo.Controls.Add(lblPersonas);
            gbTipo.Controls.Add(cmbTipo);
            gbTipo.Controls.Add(lblTipo);
            gbTipo.Location = new Point(12, 12);
            gbTipo.Name = "gbTipo";
            gbTipo.Size = new Size(550, 100);
            gbTipo.TabIndex = 0;
            gbTipo.TabStop = false;
            gbTipo.Text = "Tipo de Cabaña";
            // 
            // txtDias
            // 
            txtDias.Location = new Point(451, 44);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(70, 23);
            txtDias.TabIndex = 5;
            txtDias.TextChanged += txtDias_TextChanged;
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(416, 47);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(29, 15);
            lblDias.TabIndex = 4;
            lblDias.Text = "Días";
            // 
            // cmbPersonas
            // 
            cmbPersonas.FormattingEnabled = true;
            cmbPersonas.Location = new Point(297, 44);
            cmbPersonas.Name = "cmbPersonas";
            cmbPersonas.Size = new Size(71, 23);
            cmbPersonas.TabIndex = 3;
            // 
            // lblPersonas
            // 
            lblPersonas.AutoSize = true;
            lblPersonas.Location = new Point(237, 47);
            lblPersonas.Name = "lblPersonas";
            lblPersonas.Size = new Size(54, 15);
            lblPersonas.TabIndex = 2;
            lblPersonas.Text = "Personas";
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(56, 44);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(148, 23);
            cmbTipo.TabIndex = 1;
            cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(20, 47);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(30, 15);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo";
            // 
            // gbAdicionales
            // 
            gbAdicionales.Controls.Add(chkTelevisor);
            gbAdicionales.Controls.Add(chkHeladera);
            gbAdicionales.Controls.Add(chkCocina);
            gbAdicionales.Location = new Point(12, 118);
            gbAdicionales.Name = "gbAdicionales";
            gbAdicionales.Size = new Size(178, 134);
            gbAdicionales.TabIndex = 1;
            gbAdicionales.TabStop = false;
            gbAdicionales.Text = "Adicionales";
            // 
            // chkTelevisor
            // 
            chkTelevisor.AutoSize = true;
            chkTelevisor.Location = new Point(30, 84);
            chkTelevisor.Name = "chkTelevisor";
            chkTelevisor.Size = new Size(71, 19);
            chkTelevisor.TabIndex = 2;
            chkTelevisor.Text = "&Televisor";
            chkTelevisor.UseVisualStyleBackColor = true;
            // 
            // chkHeladera
            // 
            chkHeladera.AutoSize = true;
            chkHeladera.Location = new Point(30, 59);
            chkHeladera.Name = "chkHeladera";
            chkHeladera.Size = new Size(73, 19);
            chkHeladera.TabIndex = 1;
            chkHeladera.Text = "&Heladera";
            chkHeladera.UseVisualStyleBackColor = true;
            // 
            // chkCocina
            // 
            chkCocina.AutoSize = true;
            chkCocina.Location = new Point(30, 34);
            chkCocina.Name = "chkCocina";
            chkCocina.Size = new Size(63, 19);
            chkCocina.TabIndex = 0;
            chkCocina.Text = "&Cocina";
            chkCocina.UseVisualStyleBackColor = true;
            // 
            // gbPago
            // 
            gbPago.Controls.Add(cmbTarjeta);
            gbPago.Controls.Add(lblTarjeta);
            gbPago.Controls.Add(optTarjeta);
            gbPago.Controls.Add(optEfectivo);
            gbPago.Location = new Point(196, 118);
            gbPago.Name = "gbPago";
            gbPago.Size = new Size(366, 134);
            gbPago.TabIndex = 2;
            gbPago.TabStop = false;
            gbPago.Text = "Forma de Pago";
            // 
            // cmbTarjeta
            // 
            cmbTarjeta.FormattingEnabled = true;
            cmbTarjeta.Location = new Point(127, 94);
            cmbTarjeta.Name = "cmbTarjeta";
            cmbTarjeta.Size = new Size(210, 23);
            cmbTarjeta.TabIndex = 3;
            // 
            // lblTarjeta
            // 
            lblTarjeta.AutoSize = true;
            lblTarjeta.Location = new Point(127, 63);
            lblTarjeta.Name = "lblTarjeta";
            lblTarjeta.Size = new Size(46, 15);
            lblTarjeta.TabIndex = 2;
            lblTarjeta.Text = "Tarjetas";
            // 
            // optTarjeta
            // 
            optTarjeta.AutoSize = true;
            optTarjeta.Location = new Point(26, 59);
            optTarjeta.Name = "optTarjeta";
            optTarjeta.Size = new Size(59, 19);
            optTarjeta.TabIndex = 1;
            optTarjeta.TabStop = true;
            optTarjeta.Text = "&Tarjeta";
            optTarjeta.UseVisualStyleBackColor = true;
            optTarjeta.CheckedChanged += optTarjeta_CheckedChanged;
            // 
            // optEfectivo
            // 
            optEfectivo.AutoSize = true;
            optEfectivo.Location = new Point(26, 34);
            optEfectivo.Name = "optEfectivo";
            optEfectivo.Size = new Size(67, 19);
            optEfectivo.TabIndex = 0;
            optEfectivo.TabStop = true;
            optEfectivo.Text = "&Efectivo";
            optEfectivo.UseVisualStyleBackColor = true;
            optEfectivo.CheckedChanged += optEfectivo_CheckedChanged;
            // 
            // gbTitular
            // 
            gbTitular.Controls.Add(txtTelefonos);
            gbTitular.Controls.Add(txtNombre);
            gbTitular.Controls.Add(lblTelefonos);
            gbTitular.Controls.Add(lblNombre);
            gbTitular.Location = new Point(12, 258);
            gbTitular.Name = "gbTitular";
            gbTitular.Size = new Size(550, 133);
            gbTitular.TabIndex = 3;
            gbTitular.TabStop = false;
            gbTitular.Text = "Titular de la Reserva";
            // 
            // txtTelefonos
            // 
            txtTelefonos.Location = new Point(95, 83);
            txtTelefonos.Name = "txtTelefonos";
            txtTelefonos.Size = new Size(426, 23);
            txtTelefonos.TabIndex = 3;
            txtTelefonos.TextChanged += txtTelefonos_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(95, 42);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(426, 23);
            txtNombre.TabIndex = 2;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblTelefonos
            // 
            lblTelefonos.AutoSize = true;
            lblTelefonos.Location = new Point(20, 86);
            lblTelefonos.Name = "lblTelefonos";
            lblTelefonos.Size = new Size(57, 15);
            lblTelefonos.TabIndex = 1;
            lblTelefonos.Text = "Teléfonos";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 45);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // cmdAceptar
            // 
            cmdAceptar.Location = new Point(428, 408);
            cmdAceptar.Name = "cmdAceptar";
            cmdAceptar.Size = new Size(134, 42);
            cmdAceptar.TabIndex = 4;
            cmdAceptar.Text = "&Aceptar";
            cmdAceptar.UseVisualStyleBackColor = true;
            cmdAceptar.Click += cmdAceptar_Click;
            // 
            // frmCabaña
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(574, 471);
            Controls.Add(cmdAceptar);
            Controls.Add(gbTitular);
            Controls.Add(gbPago);
            Controls.Add(gbAdicionales);
            Controls.Add(gbTipo);
            Name = "frmCabaña";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reservas de Cabañas";
            Load += frmCabaña_Load;
            gbTipo.ResumeLayout(false);
            gbTipo.PerformLayout();
            gbAdicionales.ResumeLayout(false);
            gbAdicionales.PerformLayout();
            gbPago.ResumeLayout(false);
            gbPago.PerformLayout();
            gbTitular.ResumeLayout(false);
            gbTitular.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbTipo;
        private ComboBox cmbTipo;
        private Label lblTipo;
        private TextBox txtDias;
        private Label lblDias;
        private ComboBox cmbPersonas;
        private Label lblPersonas;
        private GroupBox gbAdicionales;
        private CheckBox chkTelevisor;
        private CheckBox chkHeladera;
        private CheckBox chkCocina;
        private GroupBox gbPago;
        private ComboBox cmbTarjeta;
        private Label lblTarjeta;
        private RadioButton optTarjeta;
        private RadioButton optEfectivo;
        private GroupBox gbTitular;
        private TextBox txtTelefonos;
        private TextBox txtNombre;
        private Label lblTelefonos;
        private Label lblNombre;
        private Button cmdAceptar;
    }
}