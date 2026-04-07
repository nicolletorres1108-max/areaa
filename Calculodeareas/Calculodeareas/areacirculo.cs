using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculodeareas
{
    public partial class areacirculo : Form
    {
        public areacirculo()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            Double radioCirculo = Convert.ToDouble(txtradio.Text);
            double area = Math.PI * Math.Pow(radioCirculo, 2);

            txtarea.Text = area.ToString("F2");
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtradio.Text = "";
            txtarea.Text = "";
            txtradio.Focus();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show("¿Desea salir del programa?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (salir == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
