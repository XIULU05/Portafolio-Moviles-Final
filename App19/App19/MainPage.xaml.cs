namespace App19;

public partial class MainPage : ContentPage
{
    // Banco de frases aleatorias para dar variedad
    private List<string> _frasesAleatorias = new List<string>
    {
        "El tiempo es el recurso más valioso. ¡Úsalo sabiamente!",
        "No cuentes los días, haz que los días cuenten.",
        "Tu edad es solo un número, tu actitud es lo que importa.",
        "Estás en la edad perfecta para empezar algo nuevo.",
        "Cada vuelta al sol es una nueva oportunidad.",
        "La juventud es un regalo de la naturaleza, pero la edad es una obra de arte.",
        "¡Estás en tu mejor momento!",
        "Recuerda: Lo mejor está por venir.",
        "Has acumulado miles de experiencias únicas.",
        "El mundo ha cambiado mucho desde que llegaste, y tú con él."
    };

    public MainPage()
    {
        InitializeComponent();
        PickerFecha.MaximumDate = DateTime.Now;
        PickerFecha.Date = new DateTime(2000, 1, 1);
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        DateTime nacimiento = PickerFecha.Date;
        DateTime hoy = DateTime.Now;

        // Cálculo Preciso
        int anios = hoy.Year - nacimiento.Year;
        int meses = hoy.Month - nacimiento.Month;
        int dias = hoy.Day - nacimiento.Day;

        if (dias < 0)
        {
            meses--;
            dias += DateTime.DaysInMonth(hoy.Year, hoy.AddMonths(-1).Month);
        }
        if (meses < 0)
        {
            anios--;
            meses += 12;
        }

        // Mostrar Resultados
        LblEdadGrande.Text = $"{anios} Años";

        if (anios == 0 && meses == 0 && dias == 0)
            LblDetalleTiempo.Text = "¡Bienvenido al mundo hoy!";
        else
            LblDetalleTiempo.Text = $"Han pasado {meses} meses y {dias} días desde tu último cumpleaños.";

        // Generar Frase Única (Mes + Aleatoria)
        LblMensajeEspecial.Text = ObtenerInsight(nacimiento);

        // Animación
        ResultCard.Opacity = 0;
        ResultCard.Scale = 0.9;
        await Task.WhenAll(
            ResultCard.FadeTo(1, 400, Easing.CubicOut),
            ResultCard.ScaleTo(1.0, 400, Easing.CubicOut)
        );
    }

    private string ObtenerInsight(DateTime fecha)
    {
        string datoMes = "";

        // Dato curioso del mes (Fijo)
        switch (fecha.Month)
        {
            case 1: datoMes = "Nacido en Enero, inicio de ciclos."; break;
            case 2: datoMes = "Febrero, el mes más corto y especial."; break;
            case 3: datoMes = "Marzo trae la primavera y renovación."; break;
            case 4: datoMes = "Abril, mes de diamantes y fuerza."; break;
            case 5: datoMes = "Mayo, el mes de las flores y la vida."; break;
            case 6: datoMes = "Junio, mitad de año y energía solar."; break;
            case 7: datoMes = "Julio, calor, verano y pasión."; break;
            case 8: datoMes = "Agosto, mes de líderes y aventuras."; break;
            case 9: datoMes = "Septiembre, sabiduría y transición."; break;
            case 10: datoMes = "Octubre, equilibrio y belleza de otoño."; break;
            case 11: datoMes = "Noviembre, intensidad y memoria."; break;
            case 12: datoMes = "Diciembre, mes de fiestas y unión."; break;
        }

        // Frase aleatoria (Variable)
        Random rnd = new Random();
        string fraseRandom = _frasesAleatorias[rnd.Next(_frasesAleatorias.Count)];

        return $"{datoMes}\n\n💡 {fraseRandom}";
    }
}