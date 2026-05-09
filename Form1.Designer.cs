namespace Conversor_de_Monedas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBox1 = new ComboBox();
            txtMonto = new TextBox();
            labelMoneda = new Label();
            labelMonto = new Label();
            buttonCalcular = new Button();
            lblMXN = new Label();
            lblUSD = new Label();
            label5 = new Label();
            lblCAD = new Label();
            lblEUR = new Label();
            label6 = new Label();
            gb_conversiones = new GroupBox();
            txtJPY = new TextBox();
            txtEUR = new TextBox();
            txtCAD = new TextBox();
            txtUSD = new TextBox();
            txtMXN = new TextBox();
            lblJPY = new Label();
            lblMXNSimbolo = new Label();
            lblUSDSimbolo = new Label();
            lblCADSimbolo = new Label();
            lblEURSimbolo = new Label();
            lblJPYSimbolo = new Label();
            gb_conversiones.SuspendLayout();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(18, 35);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(154, 23);
            comboBox1.TabIndex = 0;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(193, 37);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(129, 23);
            txtMonto.TabIndex = 1;
            // 
            // labelMoneda
            // 
            labelMoneda.AutoSize = true;
            labelMoneda.Location = new Point(60, 17);
            labelMoneda.Name = "labelMoneda";
            labelMoneda.Size = new Size(51, 15);
            labelMoneda.TabIndex = 2;
            labelMoneda.Text = "Moneda";
            // 
            // labelMonto
            // 
            labelMonto.AutoSize = true;
            labelMonto.Location = new Point(241, 17);
            labelMonto.Name = "labelMonto";
            labelMonto.Size = new Size(43, 15);
            labelMonto.TabIndex = 3;
            labelMonto.Text = "Monto";
            // 
            // buttonCalcular
            // 
            buttonCalcular.Location = new Point(219, 76);
            buttonCalcular.Name = "buttonCalcular";
            buttonCalcular.Size = new Size(75, 23);
            buttonCalcular.TabIndex = 4;
            buttonCalcular.Text = "Calcular";
            buttonCalcular.UseVisualStyleBackColor = true;
            buttonCalcular.Click += buttonCalcular_Click;
            // 
            // lblMXN
            // 
            lblMXN.AutoSize = true;
            lblMXN.Location = new Point(25, 34);
            lblMXN.Name = "lblMXN";
            lblMXN.Size = new Size(75, 15);
            lblMXN.TabIndex = 0;
            lblMXN.Text = "MXN - Pesos";
            lblMXN.Visible = false;
            // 
            // lblUSD
            // 
            lblUSD.AutoSize = true;
            lblUSD.Location = new Point(25, 77);
            lblUSD.Name = "lblUSD";
            lblUSD.Size = new Size(154, 15);
            lblUSD.TabIndex = 0;
            lblUSD.Text = "USD - Dólar Estadounidense";
            lblUSD.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(93, 53);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 0;
            // 
            // lblCAD
            // 
            lblCAD.AutoSize = true;
            lblCAD.Location = new Point(25, 121);
            lblCAD.Name = "lblCAD";
            lblCAD.Size = new Size(134, 15);
            lblCAD.TabIndex = 0;
            lblCAD.Text = "CAD - Dólar Canadiense";
            lblCAD.Visible = false;
            // 
            // lblEUR
            // 
            lblEUR.AutoSize = true;
            lblEUR.Location = new Point(25, 172);
            lblEUR.Name = "lblEUR";
            lblEUR.Size = new Size(63, 15);
            lblEUR.TabIndex = 0;
            lblEUR.Text = "EUR - Euro";
            lblEUR.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(93, 172);
            label6.Name = "label6";
            label6.Size = new Size(0, 15);
            label6.TabIndex = 0;
            // 
            // gb_conversiones
            // 
            gb_conversiones.Controls.Add(lblJPYSimbolo);
            gb_conversiones.Controls.Add(lblEURSimbolo);
            gb_conversiones.Controls.Add(lblCADSimbolo);
            gb_conversiones.Controls.Add(lblUSDSimbolo);
            gb_conversiones.Controls.Add(lblMXNSimbolo);
            gb_conversiones.Controls.Add(txtJPY);
            gb_conversiones.Controls.Add(txtEUR);
            gb_conversiones.Controls.Add(txtCAD);
            gb_conversiones.Controls.Add(txtUSD);
            gb_conversiones.Controls.Add(txtMXN);
            gb_conversiones.Controls.Add(label6);
            gb_conversiones.Controls.Add(lblJPY);
            gb_conversiones.Controls.Add(lblEUR);
            gb_conversiones.Controls.Add(lblCAD);
            gb_conversiones.Controls.Add(label5);
            gb_conversiones.Controls.Add(lblUSD);
            gb_conversiones.Controls.Add(lblMXN);
            gb_conversiones.Location = new Point(12, 135);
            gb_conversiones.Name = "gb_conversiones";
            gb_conversiones.Size = new Size(331, 281);
            gb_conversiones.TabIndex = 5;
            gb_conversiones.TabStop = false;
            gb_conversiones.Text = "Conversiones";
            // 
            // txtJPY
            // 
            txtJPY.Location = new Point(207, 217);
            txtJPY.Name = "txtJPY";
            txtJPY.Size = new Size(100, 23);
            txtJPY.TabIndex = 1;
            txtJPY.Visible = false;
            // 
            // txtEUR
            // 
            txtEUR.Location = new Point(207, 164);
            txtEUR.Name = "txtEUR";
            txtEUR.Size = new Size(100, 23);
            txtEUR.TabIndex = 1;
            txtEUR.Visible = false;
            // 
            // txtCAD
            // 
            txtCAD.Location = new Point(207, 118);
            txtCAD.Name = "txtCAD";
            txtCAD.Size = new Size(100, 23);
            txtCAD.TabIndex = 1;
            txtCAD.Visible = false;
            // 
            // txtUSD
            // 
            txtUSD.Location = new Point(207, 69);
            txtUSD.Name = "txtUSD";
            txtUSD.Size = new Size(100, 23);
            txtUSD.TabIndex = 1;
            txtUSD.Visible = false;
            // 
            // txtMXN
            // 
            txtMXN.Location = new Point(207, 31);
            txtMXN.Name = "txtMXN";
            txtMXN.Size = new Size(100, 23);
            txtMXN.TabIndex = 1;
            txtMXN.Visible = false;
            // 
            // lblJPY
            // 
            lblJPY.AutoSize = true;
            lblJPY.Location = new Point(25, 220);
            lblJPY.Name = "lblJPY";
            lblJPY.Size = new Size(100, 15);
            lblJPY.TabIndex = 0;
            lblJPY.Text = "JPY - Yen Japonés";
            lblJPY.Visible = false;
            // 
            // lblMXNSimbolo
            // 
            lblMXNSimbolo.AutoSize = true;
            lblMXNSimbolo.Location = new Point(187, 34);
            lblMXNSimbolo.Name = "lblMXNSimbolo";
            lblMXNSimbolo.Size = new Size(13, 15);
            lblMXNSimbolo.TabIndex = 2;
            lblMXNSimbolo.Text = "$";
            lblMXNSimbolo.Visible = false;
            // 
            // lblUSDSimbolo
            // 
            lblUSDSimbolo.AutoSize = true;
            lblUSDSimbolo.Location = new Point(187, 72);
            lblUSDSimbolo.Name = "lblUSDSimbolo";
            lblUSDSimbolo.Size = new Size(13, 15);
            lblUSDSimbolo.TabIndex = 2;
            lblUSDSimbolo.Text = "$";
            lblUSDSimbolo.Visible = false;
            // 
            // lblCADSimbolo
            // 
            lblCADSimbolo.AutoSize = true;
            lblCADSimbolo.Location = new Point(187, 121);
            lblCADSimbolo.Name = "lblCADSimbolo";
            lblCADSimbolo.Size = new Size(13, 15);
            lblCADSimbolo.TabIndex = 2;
            lblCADSimbolo.Text = "$";
            lblCADSimbolo.Visible = false;
            // 
            // lblEURSimbolo
            // 
            lblEURSimbolo.AutoSize = true;
            lblEURSimbolo.Location = new Point(187, 167);
            lblEURSimbolo.Name = "lblEURSimbolo";
            lblEURSimbolo.Size = new Size(13, 15);
            lblEURSimbolo.TabIndex = 2;
            lblEURSimbolo.Text = "€";
            lblEURSimbolo.Visible = false;
            // 
            // lblJPYSimbolo
            // 
            lblJPYSimbolo.AutoSize = true;
            lblJPYSimbolo.Location = new Point(187, 220);
            lblJPYSimbolo.Name = "lblJPYSimbolo";
            lblJPYSimbolo.Size = new Size(13, 15);
            lblJPYSimbolo.TabIndex = 2;
            lblJPYSimbolo.Text = "¥";
            lblJPYSimbolo.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(355, 451);
            Controls.Add(gb_conversiones);
            Controls.Add(buttonCalcular);
            Controls.Add(labelMonto);
            Controls.Add(labelMoneda);
            Controls.Add(txtMonto);
            Controls.Add(comboBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            gb_conversiones.ResumeLayout(false);
            gb_conversiones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtMonto;
        private Label labelMoneda;
        private Label labelMonto;
        private Button buttonCalcular;
        public ComboBox comboBox1;
        private Label label5;
        private Label label6;
        private GroupBox gb_conversiones;
        public Label lblMXN;
        public Label lblUSD;
        public Label lblCAD;
        public Label lblEUR;
        public Label lblJPY;
        public TextBox txtMXN;
        public TextBox txtUSD;
        public TextBox txtCAD;
        public TextBox txtEUR;
        public TextBox txtJPY;
        public Label lblMXNSimbolo;
        public Label lblUSDSimbolo;
        public Label lblCADSimbolo;
        public Label lblEURSimbolo;
        public Label lblJPYSimbolo;
    }
}
