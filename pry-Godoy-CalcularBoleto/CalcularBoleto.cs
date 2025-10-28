namespace pry_Godoy_CalcularBoleto
{
    public partial class CalcularBoleto : Form
    {
        public CalcularBoleto()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //Definir variables
            const decimal precioporkm = 5m;
            const decimal descuento = 0.5m;

            //Definir variables
            decimal distancia;
            int dias;
            if (!decimal.TryParse(txtDistancia.Text, out distancia) || distancia <= 0)
            {
                MessageBox.Show("Ingrese una distancia valida");
                return;
            }
            dias = (int)nudDias.Value;

            decimal distanciaTotal = distancia * 2;
            decimal Preciobase = distanciaTotal * precioporkm;

            //Calcular descuento
            if (distancia >= 100 && dias >=7);
            {
                Preciobase *= descuento;
            }
            //Mostrar resultado
            MessageBox.Show("bien");
        }
    }
}
