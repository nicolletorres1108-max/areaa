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
    public partial class arearectangulo : Form
    {
        public arearectangulo()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            Double baseRectangulo = Convert.ToDouble(txtbase.Text);
            Double alturaRectangulo = Convert.ToDouble(txtaltura.Text);
            Double area = baseRectangulo * alturaRectangulo;

            txtarea.Text = area.ToString();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtbase.Text = "";
            txtaltura.Text = "";
            txtarea.Text = "";
            txtbase.Focus();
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
