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
    public partial class arearombo : Form
    {
        public arearombo()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            Double diagonalMayor = Convert.ToDouble(txtmayor.Text);
            Double diagonalMenor = Convert.ToDouble(txtmenor.Text);

            double area = (diagonalMayor * diagonalMenor) / 2;

            txtarea.Text = area.ToString();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtmayor.Text = "";
            txtmenor.Text = "";
            txtarea.Text = "";
            txtmayor.Focus();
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
