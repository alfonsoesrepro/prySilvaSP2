namespace prySilvaSP2
{
    partial class frmCabaña
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mrcTipos = new Panel();
            label1 = new Label();
            lblTipos = new Label();
            lblTiposs = new Label();
            lblTipo = new Label();
            lstTipo = new ComboBox();
            lblPersonas = new Label();
            lstPersonas = new ComboBox();
            lblDias = new Label();
            txtDias = new TextBox();
            lblAdicionales = new Label();
            panel1 = new Panel();
            chkCocina = new CheckBox();
            chkHeladera = new CheckBox();
            chkTelevisor = new CheckBox();
            panel2 = new Panel();
            lblPago = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label3 = new Label();
            comboBox1 = new ComboBox();
            mrcTipos.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // mrcTipos
            // 
            mrcTipos.Controls.Add(txtDias);
            mrcTipos.Controls.Add(lblDias);
            mrcTipos.Controls.Add(lstPersonas);
            mrcTipos.Controls.Add(lblPersonas);
            mrcTipos.Controls.Add(lstTipo);
            mrcTipos.Controls.Add(lblTipo);
            mrcTipos.Controls.Add(lblTipos);
            mrcTipos.Controls.Add(label1);
            mrcTipos.Location = new Point(12, 41);
            mrcTipos.Name = "mrcTipos";
            mrcTipos.Size = new Size(605, 72);
            mrcTipos.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, -17);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // lblTipos
            // 
            lblTipos.AutoSize = true;
            lblTipos.Location = new Point(12, -17);
            lblTipos.Name = "lblTipos";
            lblTipos.Size = new Size(89, 15);
            lblTipos.TabIndex = 1;
            lblTipos.Text = "Tipo de Cabaña";
            // 
            // lblTiposs
            // 
            lblTiposs.AutoSize = true;
            lblTiposs.Location = new Point(27, 32);
            lblTiposs.Name = "lblTiposs";
            lblTiposs.Size = new Size(89, 15);
            lblTiposs.TabIndex = 1;
            lblTiposs.Text = "Tipo de Cabaña";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(37, 26);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(30, 15);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo";
            // 
            // lstTipo
            // 
            lstTipo.FormattingEnabled = true;
            lstTipo.Location = new Point(87, 22);
            lstTipo.Name = "lstTipo";
            lstTipo.Size = new Size(129, 23);
            lstTipo.TabIndex = 3;
            // 
            // lblPersonas
            // 
            lblPersonas.AutoSize = true;
            lblPersonas.Location = new Point(257, 26);
            lblPersonas.Name = "lblPersonas";
            lblPersonas.Size = new Size(54, 15);
            lblPersonas.TabIndex = 4;
            lblPersonas.Text = "Personas";
            // 
            // lstPersonas
            // 
            lstPersonas.FormattingEnabled = true;
            lstPersonas.Location = new Point(326, 22);
            lstPersonas.Name = "lstPersonas";
            lstPersonas.Size = new Size(79, 23);
            lstPersonas.TabIndex = 5;
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new Point(455, 26);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(29, 15);
            lblDias.TabIndex = 6;
            lblDias.Text = "Días";
            // 
            // txtDias
            // 
            txtDias.Location = new Point(506, 22);
            txtDias.Name = "txtDias";
            txtDias.Size = new Size(53, 23);
            txtDias.TabIndex = 7;
            // 
            // lblAdicionales
            // 
            lblAdicionales.AutoSize = true;
            lblAdicionales.Location = new Point(15, 0);
            lblAdicionales.Name = "lblAdicionales";
            lblAdicionales.Size = new Size(68, 15);
            lblAdicionales.TabIndex = 2;
            lblAdicionales.Text = "Adicionales";
            lblAdicionales.Click += label2_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(chkTelevisor);
            panel1.Controls.Add(chkHeladera);
            panel1.Controls.Add(chkCocina);
            panel1.Controls.Add(lblAdicionales);
            panel1.Location = new Point(12, 148);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 141);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // chkCocina
            // 
            chkCocina.AutoSize = true;
            chkCocina.Location = new Point(21, 40);
            chkCocina.Name = "chkCocina";
            chkCocina.Size = new Size(63, 19);
            chkCocina.TabIndex = 3;
            chkCocina.Text = "Cocina";
            chkCocina.UseVisualStyleBackColor = true;
            // 
            // chkHeladera
            // 
            chkHeladera.AutoSize = true;
            chkHeladera.Location = new Point(21, 65);
            chkHeladera.Name = "chkHeladera";
            chkHeladera.Size = new Size(73, 19);
            chkHeladera.TabIndex = 4;
            chkHeladera.Text = "Heladera";
            chkHeladera.UseVisualStyleBackColor = true;
            // 
            // chkTelevisor
            // 
            chkTelevisor.AutoSize = true;
            chkTelevisor.Location = new Point(21, 90);
            chkTelevisor.Name = "chkTelevisor";
            chkTelevisor.Size = new Size(71, 19);
            chkTelevisor.TabIndex = 4;
            chkTelevisor.Text = "Televisor";
            chkTelevisor.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(radioButton2);
            panel2.Controls.Add(radioButton1);
            panel2.Location = new Point(237, 148);
            panel2.Name = "panel2";
            panel2.Size = new Size(380, 141);
            panel2.TabIndex = 4;
            // 
            // lblPago
            // 
            lblPago.AutoSize = true;
            lblPago.Location = new Point(285, 139);
            lblPago.Name = "lblPago";
            lblPago.Size = new Size(87, 15);
            lblPago.TabIndex = 0;
            lblPago.Text = "Forma de Pago";
            lblPago.Click += label2_Click_1;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(32, 39);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(94, 19);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "radioButton1";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(32, 65);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(94, 19);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "radioButton2";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(181, 67);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 2;
            label3.Text = "label3";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(181, 99);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(177, 23);
            comboBox1.TabIndex = 3;
            // 
            // frmCabaña
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(629, 450);
            Controls.Add(lblPago);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblTiposs);
            Controls.Add(mrcTipos);
            Name = "frmCabaña";
            Text = "Reservas de cabañas";
            Load += frmCabaña_Load;
            mrcTipos.ResumeLayout(false);
            mrcTipos.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel mrcTipos;
        private Label lblTipos;
        private Label label1;
        private Label lblTiposs;
        private TextBox txtDias;
        private Label lblDias;
        private ComboBox lstPersonas;
        private Label lblPersonas;
        private ComboBox lstTipo;
        private Label lblTipo;
        private Label lblAdicionales;
        private Panel panel1;
        private CheckBox chkTelevisor;
        private CheckBox chkHeladera;
        private CheckBox chkCocina;
        private Panel panel2;
        private Label lblPago;
        private ComboBox comboBox1;
        private Label label3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
    }
}
