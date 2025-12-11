using System.Text.Json;

namespace App11;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnLoadClicked(object sender, EventArgs e)
    {
        // Animación de "Click"
        await BtnCargar.ScaleTo(0.95, 100);
        await BtnCargar.ScaleTo(1.0, 100);

        // Desvanecer botón
        await BtnCargar.FadeTo(0, 400);
        BtnCargar.IsVisible = false;

        IndicadorCarga.IsVisible = true;
        IndicadorCarga.IsRunning = true;

        try
        {
            // --- AQUÍ VA LA LÓGICA DE DATOS (IGUAL QUE ANTES) ---
            var estudiantes = new List<Estudiante>
            {
                new("21-EISN-8-011", "ANGEL GABRIEL SOTO CASTILLO"),
                new("22-EISN-8-022", "LUIS JOEL DE LA ROSA SALCEDO"),
                new("22-EISN-8-052", "AMAURY ABREU GONZALEZ"),
                new("23-MISN-8-003", "WILMARY UREÑA ADAMES"),
                new("23-SISN-8-004", "LEANDRO ELIAS REYES JOAQUIN"),
                new("23-EISN-8-065", "ERIKA MARIA VALENZUELA UPIA"),
                new("23-SISN-8-012", "WILBER DIAZ JAVIER"),
                new("23-SISN-8-014", "STALIN GUZMAN CONCEPCION"),
                new("23-MISN-8-030", "EBENEZER PINALES DE LA CRUZ"),
                new("23-SISN-8-018", "YOHN ANDEIVY CRUZ MATEO")
            };

            var nombresFemeninos = new[] { "WILMARY", "ERIKA", "ANA", "MARIA" };
            var hombres = estudiantes.Where(e => !nombresFemeninos.Any(f => e.Nombre.Contains(f))).ToList();
            var mujeres = estudiantes.Where(e => nombresFemeninos.Any(f => e.Nombre.Contains(f))).ToList();

            using var client = new HttpClient();
            // Truco: Pedimos las fotos
            var jsonHombres = await client.GetStringAsync($"https://randomuser.me/api/?results={hombres.Count}&gender=male");
            var jsonMujeres = await client.GetStringAsync($"https://randomuser.me/api/?results={mujeres.Count}&gender=female");

            var datosHombres = JsonSerializer.Deserialize<Root>(jsonHombres);
            var datosMujeres = JsonSerializer.Deserialize<Root>(jsonMujeres);

            if (datosHombres?.results != null)
                for (int i = 0; i < hombres.Count; i++)
                    hombres[i].Foto = datosHombres.results[i].picture.large;

            if (datosMujeres?.results != null)
                for (int i = 0; i < mujeres.Count; i++)
                    mujeres[i].Foto = datosMujeres.results[i].picture.large;

            var listaFinal = hombres.Concat(mujeres).OrderBy(e => e.Nombre).ToList();

            // Animación de cascada manual (agrega un poco de "drama")
            StudentList.ItemsSource = null; // Limpiar
            StudentList.ItemsSource = listaFinal;

            await Task.Delay(300);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Fallo: {ex.Message}", "OK");
            BtnCargar.Opacity = 1;
            BtnCargar.IsVisible = true;
        }
        finally
        {
            IndicadorCarga.IsRunning = false;
            IndicadorCarga.IsVisible = false;
        }
    }
}

// (Tus clases Estudiante, Root, RandomUser, Picture siguen igual abajo)
public class Estudiante
{
    public string Matricula { get; set; }
    public string Nombre { get; set; }
    public string Foto { get; set; }

    public Estudiante(string matricula, string nombre)
    {
        Matricula = matricula;
        Nombre = nombre;
        Foto = "https://via.placeholder.com/150";
    }
}
public class Root { public List<RandomUser> results { get; set; } }
public class RandomUser { public Picture picture { get; set; } }
public class Picture { public string large { get; set; } }