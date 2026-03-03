namespace AppIMC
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
            label1 = new Label();
            label2 = new Label();
            btCalcular = new Button();
            lblImc = new Label();
            lblClassif = new Label();
            numAltura = new NumericUpDown();
            numPeso = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)numAltura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPeso).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 21.75F, FontStyle.Bold);
            label1.Location = new Point(113, 44);
            label1.Name = "label1";
            label1.Size = new Size(100, 38);
            label1.TabIndex = 0;
            label1.Text = "Altura";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 21.75F, FontStyle.Bold);
            label2.Location = new Point(113, 102);
            label2.Name = "label2";
            label2.Size = new Size(81, 38);
            label2.TabIndex = 1;
            label2.Text = "Peso";
            // 
            // btCalcular
            // 
            btCalcular.Enabled = false;
            btCalcular.Font = new Font("Segoe UI Emoji", 21.75F, FontStyle.Bold);
            btCalcular.Location = new Point(93, 175);
            btCalcular.Name = "btCalcular";
            btCalcular.Size = new Size(446, 58);
            btCalcular.TabIndex = 2;
            btCalcular.Text = "Calcular";
            btCalcular.UseVisualStyleBackColor = true;
            btCalcular.Click += btCalcular_Click;
            // 
            // lblImc
            // 
            lblImc.AutoSize = true;
            lblImc.Font = new Font("Segoe UI Emoji", 21.75F, FontStyle.Bold);
            lblImc.Location = new Point(153, 285);
            lblImc.Name = "lblImc";
            lblImc.Size = new Size(0, 38);
            lblImc.TabIndex = 3;
            // 
            // lblClassif
            // 
            lblClassif.AutoSize = true;
            lblClassif.Font = new Font("Segoe UI Emoji", 21.75F, FontStyle.Bold);
            lblClassif.Location = new Point(153, 352);
            lblClassif.Name = "lblClassif";
            lblClassif.Size = new Size(0, 38);
            lblClassif.TabIndex = 4;
            lblClassif.Click += lblClassif_Click;
            // 
            // numAltura
            // 
            numAltura.DecimalPlaces = 2;
            numAltura.Font = new Font("Segoe UI Emoji", 21.75F, FontStyle.Bold);
            numAltura.Location = new Point(278, 44);
            numAltura.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numAltura.Name = "numAltura";
            numAltura.Size = new Size(120, 46);
            numAltura.TabIndex = 5;
            numAltura.ValueChanged += numAltura_ValueChanged;
            // 
            // numPeso
            // 
            numPeso.DecimalPlaces = 2;
            numPeso.Font = new Font("Segoe UI Emoji", 21.75F, FontStyle.Bold);
            numPeso.Location = new Point(278, 102);
            numPeso.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numPeso.Name = "numPeso";
            numPeso.Size = new Size(120, 46);
            numPeso.TabIndex = 6;
            numPeso.ValueChanged += numericUpDown2_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20.25F);
            label3.Location = new Point(404, 53);
            label3.Name = "label3";
            label3.Size = new Size(40, 37);
            label3.TabIndex = 7;
            label3.Text = "m";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20.25F);
            label4.Location = new Point(404, 111);
            label4.Name = "label4";
            label4.Size = new Size(46, 37);
            label4.TabIndex = 8;
            label4.Text = "kg";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(numPeso);
            Controls.Add(numAltura);
            Controls.Add(lblClassif);
            Controls.Add(lblImc);
            Controls.Add(btCalcular);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "CalculadoraIMC";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numAltura).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPeso).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btCalcular;
        private Label lblImc;
        private Label lblClassif;
        private NumericUpDown numAltura;
        private NumericUpDown numPeso;
        private Label label3;
        private Label label4;
    }
}
