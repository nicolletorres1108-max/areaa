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
    public partial class areatrapecio : Form
    {
        public areatrapecio()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            Double baseMayor = Convert.ToDouble(txtmayor.Text);
            Double baseMenor = Convert.ToDouble(txtmenor.Text);
            Double altura = Convert.ToDouble(txtaltura.Text);

            Double area = ((baseMayor + baseMenor) * altura) / 2;
            txtarea.Text = area.ToString();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtmayor.Text = "";
            txtmenor.Text = "";
            txtaltura.Text = "";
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
