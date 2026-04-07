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
    public partial class areapoligono : Form
    {
        public areapoligono()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int ladosPoligono = Convert.ToInt32(txtcantidad.Text);
            double longitudLado = Convert.ToDouble(txtlongitud.Text);
            double perimetro = ladosPoligono * longitudLado;

            double apotema = ladosPoligono * longitudLado / (2 * Math.Tan(Math.PI / ladosPoligono));

            double area = (perimetro * apotema) / 2;
            txtarea.Text = area.ToString("F2");
            MessageBox.Show("La apotema es: " + apotema.ToString());

        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtcantidad.Text = "";
            txtlongitud.Text = "";
            txtarea.Text = "";
            txtcantidad.Focus();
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
