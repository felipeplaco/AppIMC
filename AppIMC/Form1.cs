namespace AppIMC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }


        string Classificar(double imc)
        {
            if (imc < 18.5)
                return "Abaixo do peso";
            if (imc < 24.9)
                return "Peso normal";
            if (imc < 29.9)
                return "Sobrepeso";
            if (imc < 39.9)
                return "Obesidade";
            if (imc > 40)
                return "Obesidade grave";
            return "Obesidade mórbida";
        }

        private void numAltura_ValueChanged(object sender, EventArgs e)
        {
            decimal a = numAltura.Value;
            /* if(a != 0)
                btCalcular.Enabled = true;
            else
                btCalcular.Enabled = false; */
            btCalcular.Enabled = (a != 0);
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            double alt, peso, imc;
            alt = (double)numAltura.Value;
            peso = (double)numPeso.Value;

            imc = peso / Math.Pow(alt, 2);

            lblImc.Text = $"IMC: {imc:F2} kg/m²";
            lblClassif.Text = Classificar(imc);
        }

        private void lblClassif_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
