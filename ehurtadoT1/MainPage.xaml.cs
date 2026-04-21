namespace ehurtadoT1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCalcularClicked(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtSalario.Text))
            {
                await DisplayAlert("Error", "Por favor completa todos los campos", "OK");
                return;
            }

            // Obtener datos
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string edad = txtEdad.Text;

            // Validar salario numérico
            double salario;
            if (!double.TryParse(txtSalario.Text, out salario))
            {
                await DisplayAlert("Error", "El salario debe ser numérico", "OK");
                return;
            }

            // Calcular aporte (9.45%)
            double aporte = salario * 0.0945;

            // Mostrar resultado
            await DisplayAlert("Resultado",
                "Bienvenido " + nombre + " " + apellido + "\n" +
                "Tienes " + edad + " años\n" +
                "Tu aporte mensual es " + aporte.ToString("0.00"),
                "OK");
        }
    }
}