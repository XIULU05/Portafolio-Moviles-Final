namespace App15;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        // 1. Limpieza y Animación visual
        ResultLabel.Text = "Calculando...";
        ResultLabel.TextColor = Color.FromArgb("#7F8C8D"); // Gris mientras piensa

        // 2. Validación
        if (!int.TryParse(InputEntry.Text, out int n))
        {
            ResultLabel.Text = "⚠️ Error: Por favor ingresa un número válido.";
            ResultLabel.TextColor = Colors.Red;
            return;
        }

        if (n < 0)
        {
            ResultLabel.Text = "⚠️ Error: El número debe ser positivo.";
            ResultLabel.TextColor = Colors.Red;
            return;
        }

        if (n > 50) // Límite de seguridad para no congelar el celular
        {
            ResultLabel.Text = "⚠️ El número es muy grande. Prueba con uno menor a 50 para ver la secuencia completa.";
            ResultLabel.TextColor = Colors.Orange;
            return;
        }

        // 3. Cálculo
        try
        {
            var secuencia = GenerateFibonacci(n);

            // 4. Mostrar Resultado
            string resultadoTexto = string.Join(" → ", secuencia);
            ResultLabel.TextColor = Color.FromArgb("#1A1A1A"); // Negro fuerte
            ResultLabel.Text = $"Secuencia hasta F({n}):\n\n{resultadoTexto}";
        }
        catch (Exception ex)
        {
            ResultLabel.Text = "Ocurrió un error inesperado.";
        }
    }

    // Algoritmo de Fibonacci (Iterativo para mejor rendimiento en listas)
    private List<int> GenerateFibonacci(int count)
    {
        var fib = new List<int>();

        // Casos base
        if (count >= 0) fib.Add(0);
        if (count >= 1) fib.Add(1);

        // Generar el resto
        for (int i = 2; i <= count; i++)
        {
            int next = fib[i - 1] + fib[i - 2];
            fib.Add(next);
        }

        return fib;
    }
}