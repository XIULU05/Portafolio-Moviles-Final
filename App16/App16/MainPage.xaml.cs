namespace App16;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        // Animación simple de texto
        ResultLabel.Opacity = 0;

        // 1. Validación
        if (!long.TryParse(InputEntry.Text, out long n))
        {
            MostrarError("⚠️ Por favor ingresa un número entero.");
            return;
        }

        if (n < 0)
        {
            MostrarError("⚠️ El factorial no existe para números negativos.");
            return;
        }

        if (n > 20)
        {
            MostrarError("⚠️ El número es muy grande (Máx: 20). El resultado sería infinito para este celular.");
            return;
        }

        // 2. Cálculo del Factorial (Bucle Descendente)
        long resultado = 1;
        string pasos = "";

        // Si es 0 o 1, el resultado es 1 directo
        if (n == 0 || n == 1)
        {
            pasos = $"El factorial de {n} es 1 por definición.";
        }
        else
        {
            // Construimos la cadena visual "5 x 4 x 3..."
            for (long i = n; i >= 1; i--)
            {
                resultado *= i;
                pasos += (i == 1) ? $"{i}" : $"{i} × ";
            }
        }

        // 3. Mostrar Resultado
        ResultLabel.TextColor = Color.FromArgb("#4A148C"); // Morado oscuro
        ResultLabel.Text = $"🧮 Operación:\n{n}! = {pasos}\n\n✨ Resultado Final:\n{resultado:N0}";

        // Animación de entrada
        ResultLabel.FadeTo(1, 500);
    }

    private void MostrarError(string mensaje)
    {
        ResultLabel.TextColor = Colors.Red;
        ResultLabel.Text = mensaje;
        ResultLabel.FadeTo(1, 300);
    }
}