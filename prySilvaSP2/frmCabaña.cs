using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace prySilvaSP2
{
    public partial class frmCabaña : Form
    {
        public frmCabaña()
        {
            InitializeComponent();
        }

        private const float tipoA = 20;
        public const float tipoB = 34;
        const float cocina = 1;
        const float heladera = 1.5f;
        const float televisor = 2;
        const float porPersona = 1;

        //Botón de comando "Aceptar"
        private void cmdAceptar_Click(object sender, EventArgs e)
        {
            int dias;
            float precioBase;
            float adicionales = 0;
            float recargo;
            float precioTotal;
          
            //Se calculan los días
            dias = int.Parse(txtDias.Text);
                        
            if (cmbTipo.SelectedItem == "Tipo A")
            {
                precioBase = tipoA;
            }
            else
            {
                precioBase = tipoB;
            }

            //Se calcula el precio base + por persona
            precioBase = precioBase + (porPersona * int.Parse(cmbPersonas.Text));

            //Se calculan los adicionales
            if (chkCocina.Checked == true)
            {
                adicionales = adicionales + cocina;
            }
            if (chkHeladera.Checked == true)
            {
                adicionales = adicionales + heladera;
            }
            if (chkTelevisor.Checked == true)
            {
                adicionales = adicionales + televisor;
            }
                        
            precioTotal = (precioBase + adicionales) * dias;

            //Se calcula el recargo por tarjeta
            if (optTarjeta.Checked == true)
            {
                if (cmbTarjeta.SelectedItem == "Card Red")
                {
                    recargo = precioTotal * 10 / 100;
                }
                else
                {
                    recargo = precioTotal * 20 / 100;
                }

                //Se calcula el precio total
                precioTotal = precioTotal + recargo;
            }
                      
            MessageBox.Show("Total = US$ " + precioTotal.ToString(), "Importe de la reserva", MessageBoxButtons.OK, MessageBoxIcon.Information);
                       
            cmbTipo.SelectedItem = "Tipo A";
            txtDias.Text = "1";
            chkCocina.Checked = false;
            chkHeladera.Checked = false;
            chkTelevisor.Checked = false;            
            optEfectivo.Checked = true;
            txtNombre.Text = "";
            txtTelefonos.Text = "";
        }

        // Formulario
        private void frmCabaña_Load(object sender, EventArgs e)
        {
            //Primer marco
            cmbTipo.Items.Clear();
            cmbTipo.Items.Add("Tipo A");
            cmbTipo.Items.Add("Tipo B");
            cmbTipo.SelectedItem = "Tipo A";
            txtDias.Text = "1";

            //Segundo marco
            chkCocina.Checked = false;
            chkHeladera.Checked = false;
            chkTelevisor.Checked = false;

            //Tercer marco
            optEfectivo.Checked = true;
            cmbTarjeta.Items.Clear();
            cmbTarjeta.Items.Add("");
            cmbTarjeta.Items.Add("Card Red");
            cmbTarjeta.Items.Add("Card Green");
            cmbTarjeta.Items.Add("Card Blue");

            //Cuarto marco
            txtNombre.Text = "";
            txtTelefonos.Text = "";

            cmdAceptar.Enabled = false;
        }

        // Combo cmbTipo al Combo cmbPersonas
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = 0;
            cmbPersonas.Items.Clear();

            if (cmbTipo.SelectedItem == "Tipo A") // o cmbTipo.SelectedIndex == 0            
            {
                for (i = 1; i <= 4; i++)
                {
                    cmbPersonas.Items.Add(i);
                }
            }
            else
            {
                for (i = 1; i <= 8; i++)
                {
                    cmbPersonas.Items.Add(i);
                }
            }

            cmbPersonas.SelectedItem = 1;

        }

        // Botones de opción
        private void optEfectivo_CheckedChanged(object sender, EventArgs e)
        {
            cmbTarjeta.Enabled = false;
            cmbTarjeta.SelectedItem = "";
        }

        private void optTarjeta_CheckedChanged(object sender, EventArgs e)
        {
            cmbTarjeta.Enabled = true;
            cmbTarjeta.SelectedItem = "Card Red";
        }

        // Cajas de texto
        private void txtDias_TextChanged(object sender, EventArgs e)
        {            
            if (txtDias.Text != "" && txtDias.Text != "0" &&
            txtNombre.Text != "" && txtTelefonos.Text != "")
            {
                cmdAceptar.Enabled = true;
            }
            else
            {
                cmdAceptar.Enabled = false;
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtDias.Text != "" && txtDias.Text != "0" &&
            txtNombre.Text != "" && txtTelefonos.Text != "")
            {
                cmdAceptar.Enabled = true;
            }
            else
            {
                cmdAceptar.Enabled = false;
            }
        }

        private void txtTelefonos_TextChanged(object sender, EventArgs e)
        {
            if (txtDias.Text != "" && txtDias.Text != "0" &&
            txtNombre.Text != "" && txtTelefonos.Text != "")
            {
                cmdAceptar.Enabled = true;
            }
            else
            {
                cmdAceptar.Enabled = false;
            }
        }
    }
}