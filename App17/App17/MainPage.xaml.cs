namespace App17;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnConvertClicked(object sender, EventArgs e)
    {
        // 1. Ocultar teclado
        InputCelsius.IsEnabled = false;
        InputCelsius.IsEnabled = true;

        // 2. Validación
        if (string.IsNullOrEmpty(InputCelsius.Text))
        {
            LblKelvin.Text = "---";
            LblFahrenheit.Text = "---";
            return;
        }

        if (double.TryParse(InputCelsius.Text, out double celsius))
        {
            // 3. Cálculo Matemático
            double kelvin = celsius + 273.15;
            double fahrenheit = (celsius * 9 / 5) + 32;

            // 4. Mostrar Resultados
            LblKelvin.Text = kelvin.ToString("F2");      // F2 = 2 decimales
            LblFahrenheit.Text = fahrenheit.ToString("F2");
        }
        else
        {
            DisplayAlert("Error", "Ingresa solo números válidos", "OK");
        }
    }
}