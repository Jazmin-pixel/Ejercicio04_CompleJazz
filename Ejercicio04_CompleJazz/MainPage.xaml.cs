namespace Ejercicio04_CompleJazz
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            int numero = Convert.ToInt32(txtNumero.Text);

            double cuadrado = Math.Pow(numero, 2);
            double cubo = Math.Pow(numero, 3);

            txtCuadrado.Text = cuadrado.ToString();
            txtCubo.Text = cubo.ToString();
        }
    }
}
