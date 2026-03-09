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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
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
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // btCalcular
            // 
            resources.ApplyResources(btCalcular, "btCalcular");
            btCalcular.Name = "btCalcular";
            btCalcular.UseVisualStyleBackColor = true;
            btCalcular.Click += btCalcular_Click;
            // 
            // lblImc
            // 
            resources.ApplyResources(lblImc, "lblImc");
            lblImc.Name = "lblImc";
            // 
            // lblClassif
            // 
            resources.ApplyResources(lblClassif, "lblClassif");
            lblClassif.Name = "lblClassif";
            lblClassif.Click += lblClassif_Click;
            // 
            // numAltura
            // 
            resources.ApplyResources(numAltura, "numAltura");
            numAltura.DecimalPlaces = 2;
            numAltura.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numAltura.Name = "numAltura";
            numAltura.ValueChanged += numAltura_ValueChanged;
            // 
            // numPeso
            // 
            resources.ApplyResources(numPeso, "numPeso");
            numPeso.DecimalPlaces = 2;
            numPeso.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numPeso.Name = "numPeso";
            numPeso.ValueChanged += numericUpDown2_ValueChanged;
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            label3.Click += this.label3_Click;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            label4.Click += label4_Click;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(numPeso);
            Controls.Add(numAltura);
            Controls.Add(lblClassif);
            Controls.Add(lblImc);
            Controls.Add(btCalcular);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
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
