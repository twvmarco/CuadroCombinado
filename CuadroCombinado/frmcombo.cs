using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CuadroCombinado
{
    public partial class frmcombo : Form
    {
        public frmcombo()
        {
            InitializeComponent();
        }

        private void cmbpais_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void frmcombo_Load(object sender, EventArgs e)
        {
            cmbpais.Items.Add("Honduras");
            cmbpais.Items.Add("Guatemala");
            cmbpais.Items.Add("Costa Rica");
            cmbpais.Items.Add("El Salvador");
            cmbpais.Items.Add("Nicaragua");
        }

        private void btnver_Click(object sender, EventArgs e)
        {
            if (cmbpais.Text == "Honduras")
            {
                MessageBox.Show("La capital es tegucigalpa", "Geografia");
            }
            else if (cmbpais.Text == "Costa Rica")
            {
                MessageBox.Show("La capital es San Jose", "Geografia");
            }
            else if (cmbpais.Text == "Nicaragua")
            {
                MessageBox.Show("La capital es Managua", "Geografia");
            }
            else if (cmbpais.Text == "El Salvador")
            {
                MessageBox.Show("La capital es San Salvador", "Geografia");
            }
            else
            {
                MessageBox.Show("La capital es Guatemala", "Geografia");
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult respuesta;
            respuesta = MessageBox.Show(" Desea salir del programa?", "Confirmar  salida",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }

        }
    }
}
