using System.Text;

namespace App18;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnVerificarClicked(object sender, EventArgs e)
    {
        // Ocultar resultado anterior
        ResultCard.Opacity = 0;

        string textoOriginal = InputEntry.Text;

        // Validación básica
        if (string.IsNullOrWhiteSpace(textoOriginal))
        {
            await DisplayAlert("Atención", "Por favor escribe una palabra o frase.", "OK");
            return;
        }

        // 1. Limpieza de texto (Quitar espacios, acentos, símbolos)
        string textoLimpio = LimpiarCadena(textoOriginal);

        // 2. Invertir la cadena
        char[] arrayCaracteres = textoLimpio.ToCharArray();
        Array.Reverse(arrayCaracteres);
        string textoInvertido = new string(arrayCaracteres);

        // 3. Comparar
        bool esPalindromo = textoLimpio == textoInvertido;

        // 4. Mostrar Resultado
        if (esPalindromo)
        {
            ResultIcon.Text = "✅";
            ResultLabel.Text = "¡ES SIMÉTRICO!";
            ResultLabel.TextColor = Color.FromArgb("#00C853"); // Verde Éxito
            ResultDetail.Text = $"\"{textoOriginal}\" se lee igual en ambas direcciones.";
        }
        else
        {
            ResultIcon.Text = "❌";
            ResultLabel.Text = "NO ES SIMÉTRICO";
            ResultLabel.TextColor = Color.FromArgb("#D50000"); // Rojo Error

            // Mostramos cómo se ve al revés para educar al usuario
            ResultDetail.Text = $"Leído al revés suena:\n\"{InvertirFraseReal(textoOriginal)}\"";
        }

        // Animación de aparición suave
        await ResultCard.FadeTo(1, 500, Easing.SpringOut);
    }

    // Función auxiliar para limpiar (quita tildes, espacios y signos)
    private string LimpiarCadena(string texto)
    {
        if (string.IsNullOrEmpty(texto)) return "";

        string normalizado = texto.ToLower().Normalize(NormalizationForm.FormD);
        StringBuilder builder = new StringBuilder();

        foreach (char c in normalizado)
        {
            // Solo aceptamos letras y números (ignoramos tildes separadas y signos)
            if (char.IsLetterOrDigit(c))
            {
                builder.Append(c);
            }
        }

        return builder.ToString();
    }

    // Función extra solo para mostrar el texto al revés visualmente (sin limpiar)
    private string InvertirFraseReal(string texto)
    {
        char[] array = texto.ToCharArray();
        Array.Reverse(array);
        return new string(array);
    }
}