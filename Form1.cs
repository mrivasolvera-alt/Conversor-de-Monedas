using System;
using System.Windows.Forms;
using System.Security.Cryptography.X509Certificates;

namespace Conversor_de_Monedas
{
    public partial class Form1 : Form
    {
        public ClsMonto Monto = new ClsMonto();
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("USD - Dólar Estadounidense");
            comboBox1.Items.Add("MXN - Peso Mexicano");
            comboBox1.Items.Add("CAD - Dólar Canadiense");
            comboBox1.Items.Add("EUR - Euro");
            comboBox1.Items.Add("JPY - Yen Japonés");

        }

        private bool ObtenerMonto(out decimal valor)
        {
            return decimal.TryParse(txtMonto.Text, out valor);
        }

        private void buttonCalcular_Click(object sender, EventArgs e)
        {
   
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona una moneda");
                    return;
                }
                if (!decimal.TryParse(txtMonto.Text, out decimal monto))
                {
                    MessageBox.Show("Selecciona una valor numerico a convertir");
                    return;
                }
            if (this.ObtenerMonto(out decimal valor))
            {
                this.Monto.MontoRecibido = valor;
                Form2 ventana = new Form2(this.Monto);
                ventana.ShowDialog();
            }
        }
    }
    public class ClsMonto
    {
        public decimal MontoRecibido { get; set; }
    }
}
