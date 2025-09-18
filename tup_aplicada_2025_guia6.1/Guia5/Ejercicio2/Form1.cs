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

namespace Ejercicio2
{
    public partial class Form1 : Form
    {

        public List<string> apellidos = new List<string>{ "Hernandez", "Saavedra", "Acosta", "Jacob", "Heinze", "Fischer", "Campos" };

        public List<string> nombres = new List<string> {
    "Adriana", "Elizabet", "José", "María", "Ernesto", "Sebastian", "Julio",
    "Ester", "Ariel", "Betiana", "Silvina", "Ana", "Leandro", "Ayelen", "Daniela", "Miguel"
};

        public Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StringBuilder salida = new StringBuilder();
            for (int i = 0; i < 10000; i++)
            {



                int idx2 = rnd.Next(0, apellidos.Count()-1);
                int idx1 = rnd.Next(0, nombres.Count()-1);

                salida.AppendLine($"{nombres[idx1]}, {apellidos[idx2]}");

            }
            textBox1.Clear();
            textBox1.Text = salida.ToString();


        }
    }
}
