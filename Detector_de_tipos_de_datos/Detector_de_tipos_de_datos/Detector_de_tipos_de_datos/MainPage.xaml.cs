using System;
using Xamarin.Forms; // Usamos Xamarin.Forms

// El namespace es el correcto
namespace Detector_de_tipos_de_datos
{
    // Hacemos que la clase sea parcial y herede de ContentPage
    public partial class MainPage : ContentPage
    {
        // 1. DECLARACIÓN: Declaramos las variables privadas para los controles de la UI
        private Entry inputField;
        private Label resultLabel;

        public MainPage()
        {
            InitializeComponent();

            // 2. ENLACE MANUAL: Usamos FindByName para enlazar las variables con los controles del XAML
            // Esto garantiza que el código C# pueda acceder a ellos.
            inputField = this.FindByName<Entry>("InputField");
            resultLabel = this.FindByName<Label>("ResultLabel");
        }

        // --- LÓGICA DEL BOTÓN ---

        private void OnDetermineDataTypeClicked(object sender, EventArgs e)
        {
            try
            {
                // 3. USO: Ahora usamos las variables privadas (inputField y resultLabel)
                // en lugar de los nombres directos del XAML (InputField y ResultLabel).
                string input = inputField.Text;

                if (string.IsNullOrWhiteSpace(input))
                {
                    resultLabel.Text = "La entrada no puede estar vacía.";
                    return;
                }

                string result = DetermineDataType(input);
                resultLabel.Text = result;
            }
            catch (Exception ex)
            {
                resultLabel.Text = $"Error: {ex.Message}";
            }
        }

        // --- LÓGICA DE DETECCIÓN DE TIPO DE DATO ---

        private string DetermineDataType(string input)
        {
            // La lógica de detección de tipos permanece igual
            if (int.TryParse(input, out int intValue)) return "El tipo de dato es: int";
            if (double.TryParse(input, out double doubleValue)) return "El tipo de dato es: double";

            if (DateTime.TryParse(input, out DateTime parsedDate))
            {
                string dateTypeInfo = $"El tipo de dato es: DateTime\nFormato: {parsedDate:yyyy-MM-dd}\nDía de la semana: {parsedDate.DayOfWeek}\nMes: {parsedDate.Month}\nAño: {parsedDate.Year}";
                return dateTypeInfo;
            }

            if (bool.TryParse(input, out bool boolValue)) return "El tipo de dato es: bool";
            if (input.Length == 1 && !char.IsWhiteSpace(input, 0)) return "El tipo de dato es: char";
            if (decimal.TryParse(input, out decimal decimalValue)) return "El tipo de dato es: decimal";
            if (byte.TryParse(input, out byte byteValue)) return "El tipo de dato es: byte";
            if (long.TryParse(input, out long longValue)) return "El tipo de dato es: long";
            if (short.TryParse(input, out short shortValue)) return "El tipo de dato es: short";

            return "El tipo de dato es: string";
        }
    }
}