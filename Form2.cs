using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Conversor_de_Monedas
{
    public partial class Form2 : Form
    {
        private ClsMonto ObjMonto;
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(ClsMonto montoF1) : this()
        {
            this.ObjMonto = montoF1;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            checkedListBox1.Items.Clear();

            checkedListBox1.Items.Add("MXN - Peso Mexicano");
            checkedListBox1.Items.Add("USD - Dólar Estadounidense");
            checkedListBox1.Items.Add("CAD - Dólar Canadiense");
            checkedListBox1.Items.Add("EUR - Euro");
            checkedListBox1.Items.Add("JPY - Yen Japonés");

            Form1 val = (Form1)Application.OpenForms["Form1"];

            if (val != null && val.comboBox1.SelectedItem != null)
            {
                string seleccionada = val.comboBox1.SelectedItem.ToString();

                if (checkedListBox1.Items.Contains(seleccionada))
                {
                    checkedListBox1.Items.Remove(seleccionada);
                }
            }
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpiar(Form1 cam) 
        {
            cam.txtMXN.Visible = false;
            cam.lblMXN.Visible = false;
            cam.txtUSD.Visible = false;
            cam.lblUSD.Visible = false;
            cam.txtCAD.Visible = false;
            cam.lblCAD.Visible = false;
            cam.txtEUR.Visible = false;
            cam.lblEUR.Visible = false;
            cam.txtJPY.Visible = false;
            cam.lblJPY.Visible = false;
        }

        private void buttonAceptar_Click(object sender, EventArgs e)
        {
            Form1 cam = (Form1)Application.OpenForms["Form1"];
            string origen = cam.comboBox1.Text;
            decimal cantidad = this.ObjMonto.MontoRecibido;

            Limpiar(cam);

            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                string monConvertir = checkedListBox1.CheckedItems[i].ToString();
                decimal valConversion = Conversiones(origen, monConvertir);
                decimal resultado = cantidad * valConversion;

                if (monConvertir.Contains("USD"))
                {
                    cam.txtUSD.Text = resultado.ToString("N2");
                    cam.txtUSD.Visible = true;
                    cam.lblUSD.Visible = true;
                    cam.lblUSDSimbolo.Visible = true;
                }
                if (monConvertir.Contains("MXN"))
                {
                    cam.txtMXN.Text = resultado.ToString("N2");
                    cam.txtMXN.Visible = true;
                    cam.lblMXN.Visible = true;
                    cam.lblMXNSimbolo.Visible = true;
                }
                if (monConvertir.Contains("CAD"))
                {
                    cam.txtCAD.Text = resultado.ToString("N2");
                    cam.txtCAD.Visible = true;
                    cam.lblCAD.Visible = true;
                    cam.lblCADSimbolo.Visible = true;
                }
                if (monConvertir.Contains("EUR"))
                {
                    cam.txtEUR.Text = resultado.ToString("N2");
                    cam.txtEUR.Visible = true;
                    cam.lblEUR.Visible = true;
                    cam.lblEURSimbolo.Visible = true;
                }
                if (monConvertir.Contains("JPY"))
                {
                    cam.txtJPY.Text = resultado.ToString("N2");
                    cam.txtJPY.Visible = true;
                    cam.lblJPY.Visible = true;
                    cam.lblJPYSimbolo.Visible = true;
                }
            }
            this.Close();
        }

        private decimal Conversiones(string origen, string destino)
        {   //en decimales m
            if (origen.Contains("USD"))
            {
                if (destino.Contains("MXN"))
                    return 17.38m;
                if (destino.Contains("CAD")) 
                    return 1.36m;
                if (destino.Contains("EUR")) 
                    return 0.86m;
                if (destino.Contains("JPY")) 
                    return 157.92m;
            }
            if (origen.Contains("MXN"))
            {
                if (destino.Contains("USD")) 
                    return 0.06m;
                if (destino.Contains("CAD")) 
                    return 0.08m;
                if (destino.Contains("EUR")) 
                    return 0.05m;
                if (destino.Contains("JPY")) 
                    return 9.09m;
            }
            if (origen.Contains("CAD"))
            {
                if (destino.Contains("USD")) 
                    return 0.73m;
                if (destino.Contains("MXN")) 
                    return 12.76m;
                if (destino.Contains("EUR")) 
                    return 0.63m;
                if (destino.Contains("JPY")) 
                    return 115.88m;
            }
            if (origen.Contains("EUR"))
            {
                if (destino.Contains("USD")) 
                    return 1.17m;
                if (destino.Contains("MXN")) 
                    return 20.32m;
                if (destino.Contains("CAD")) 
                    return 1.59m;
                if (destino.Contains("JPY")) 
                    return 184.66m;
            }
            if (origen.Contains("JPY"))
            {
                if (destino.Contains("USD")) 
                    return 0.0063m;
                if (destino.Contains("MXN"))
                    return 0.1101m;
                if (destino.Contains("CAD")) 
                    return 0.0086m;
                if (destino.Contains("EUR")) 
                    return 0.0054m;
            }
                return 1;
        }
    }
}
