using System.Text.RegularExpressions; // Necesario para validar formatos

namespace App21;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCalcularClicked(object sender, EventArgs e)
    {
        ResultCard.Opacity = 0;

        // --- 1. VALIDACIÓN DEL NOMBRE (Solo letras y espacios) ---
        string nombre = EntNombre.Text;
        // Regex: Solo permite letras (a-z, A-Z), acentos y espacios. Mínimo 3 letras.
        if (string.IsNullOrWhiteSpace(nombre) || !Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]{3,}$"))
        {
            await MostrarErrorMagico(
                EntNombre, BrdNombre,
                "El nombre no es válido (sin números).",
                "Robert Santana" // Ejemplo que escribirá el fantasma
            );
            return;
        }
        else
        {
            await MostrarExito(BrdNombre); // Se pone verde si está bien
        }

        // --- 2. VALIDACIÓN DE MATRÍCULA (Formato Estricto) ---
        string matricula = EntMatricula.Text;
        // Regex: 2 digitos - 4 letras - 1 digito - 3 digitos (Ej: 23-SISM-1-012)
        // O ajusta según tu formato real. Aquí uso uno genérico flexible: ##-AAAA-#-###
        if (string.IsNullOrWhiteSpace(matricula) || !Regex.IsMatch(matricula, @"^\d{2}-[a-zA-Z]{4}-\d-\d{3}$"))
        {
            await MostrarErrorMagico(
                EntMatricula, BrdMatricula,
                "Formato incorrecto. Ejemplo:",
                "23-SISM-1-012" // Ejemplo fantasma
            );
            return;
        }
        else
        {
            await MostrarExito(BrdMatricula);
        }

        // --- 3. VALIDACIÓN DE NOTAS ---
        if (!ValidarNota(EntAsistencia.Text, 10, out double asistencia)) return;
        if (!ValidarNota(EntPractica.Text, 20, out double practica)) return;
        if (!ValidarNota(EntParcial.Text, 20, out double parcial)) return;
        if (!ValidarNota(EntFinal.Text, 50, out double final)) return;

        // --- 4. CÁLCULO ---
        double notaTotal = asistencia + practica + parcial + final;

        string letra = "";
        string estado = "";
        Color colorEstado = Colors.Gray;

        if (notaTotal >= 90) { letra = "A"; estado = "EXCELENTE"; colorEstado = Color.FromArgb("#00C853"); }
        else if (notaTotal >= 80) { letra = "B"; estado = "MUY BIEN"; colorEstado = Color.FromArgb("#69F0AE"); }
        else if (notaTotal >= 75) { letra = "C"; estado = "BUENO"; colorEstado = Color.FromArgb("#FFD740"); }
        else if (notaTotal >= 70) { letra = "D"; estado = "REGULAR"; colorEstado = Color.FromArgb("#FFAB40"); }
        else if (notaTotal >= 60) { letra = "FE"; estado = "REPROBADO"; colorEstado = Color.FromArgb("#FF5252"); }
        else if (notaTotal >= 50) { letra = "FI"; estado = "REPROBADO"; colorEstado = Color.FromArgb("#D32F2F"); }
        else { letra = "F"; estado = "REPROBADO"; colorEstado = Color.FromArgb("#B71C1C"); }

        LblNota.Text = notaTotal.ToString("0");
        LblNota.TextColor = colorEstado;

        LblLetra.Text = letra;
        LblLetra.TextColor = colorEstado;
        BadgeLetra.Stroke = colorEstado;
        BadgeLetra.BackgroundColor = colorEstado.WithAlpha(0.1f);

        LblEstado.Text = estado;
        LblEstado.TextColor = colorEstado;

        ResultCard.Stroke = colorEstado;

        await ResultCard.FadeTo(1, 500, Easing.SpringOut);
    }

    // --- LA MAGIA: EFECTO FANTASMA ---
    private async Task MostrarErrorMagico(Entry entry, Border border, string mensajeError, string ejemplo)
    {
        // 1. Alerta respetuosa
        await DisplayAlert("Formato Incorrecto", mensajeError, "Entendido");

        // 2. Poner Borde Rojo
        border.Stroke = Colors.Red;

        // 3. Limpiar y Preparar animación
        entry.Text = "";
        entry.Placeholder = "";
        entry.TextColor = Colors.Gray; // Color de "ejemplo"

        // 4. Escribir letra por letra (Ghost Typing)
        foreach (char c in ejemplo)
        {
            entry.Text += c;
            await Task.Delay(50); // Velocidad de escritura
        }

        // 5. Esperar para que el usuario lea
        await Task.Delay(1500);

        // 6. Borrar todo y dejar listo para el usuario
        entry.Text = "";
        entry.Placeholder = ejemplo; // Dejar el ejemplo como placeholder
        entry.TextColor = Color.FromArgb("#333"); // Volver a color normal
    }

    private async Task MostrarExito(Border border)
    {
        // Borde Verde Sutil
        border.Stroke = Color.FromArgb("#00C853");
        await Task.Delay(100);
    }

    private bool ValidarNota(string texto, int maximo, out double valor)
    {
        valor = 0;
        if (!double.TryParse(texto, out double n))
        {
            DisplayAlert("Error Numérico", "Ingresa solo números en las notas.", "OK");
            return false;
        }

        if (n < 0 || n > maximo)
        {
            DisplayAlert("Rango Inválido", $"La nota debe ser entre 0 y {maximo}.", "OK");
            return false;
        }

        valor = n;
        return true;
    }
}