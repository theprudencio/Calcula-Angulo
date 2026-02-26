using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculaAngulo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CalculaAngulo angulo  = new CalculaAngulo();
            angulo.setGrau(txt_angulo.Text);

            string radianos = (float.Parse(txt_angulo.Text) * Math.PI / 180).ToString();

            txt_seno.Text = angulo.calculaSeno(radianos);
            txt_cosseno.Text = angulo.calculaCos(radianos);
            txt_tangente.Text = angulo.calculaTag(radianos);
            txt_secante.Text = angulo.calculaSec(radianos);
        }
    }
}
