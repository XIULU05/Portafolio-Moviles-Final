using System.Collections.ObjectModel;
using System.Text.Json;

namespace App10;

public partial class MainPage : ContentPage
{
    // URL de la API (Datos de prueba)
    private const string UrlApi = "https://jsonplaceholder.typicode.com/users";

    private readonly HttpClient _cliente = new HttpClient();

    // Lista automática que actualiza la pantalla
    public ObservableCollection<Usuario> Usuarios { get; set; } = new ObservableCollection<Usuario>();

    public MainPage()
    {
        InitializeComponent();
        // Conectar la lista visual con los datos
        ListaUsuarios.ItemsSource = Usuarios;
    }

    private async void OnCargarClicked(object sender, EventArgs e)
    {
        // 1. Animación visual del botón (Rebote)
        await BtnCargar.ScaleTo(0.95, 100);
        await BtnCargar.ScaleTo(1.0, 100);

        // 2. 🔥 EFECTO DESVANECER (El botón desaparece suavemente)
        await BtnCargar.FadeTo(0, 500);
        BtnCargar.IsVisible = false;

        // 3. Mostrar el círculo de carga
        IndicadorCarga.IsVisible = true;
        IndicadorCarga.IsRunning = true;

        try
        {
            // Pequeña espera para que se note la carga
            await Task.Delay(500);

            // Descargar datos de Internet
            string json = await _cliente.GetStringAsync(UrlApi);

            // Convertir texto a Objetos C#
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var listaDatos = JsonSerializer.Deserialize<List<Usuario>>(json, opciones);

            if (listaDatos != null)
            {
                Usuarios.Clear();
                foreach (var user in listaDatos)
                {
                    Usuarios.Add(user);
                    // Efecto cascada: aparecen uno tras otro rápido
                    await Task.Delay(50);
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo conectar: {ex.Message}", "OK");

            // Si falla, mostramos el botón de nuevo para reintentar
            BtnCargar.Opacity = 1;
            BtnCargar.IsVisible = true;
        }
        finally
        {
            // Ocultar carga siempre
            IndicadorCarga.IsRunning = false;
            IndicadorCarga.IsVisible = false;
        }
    }
}

// --- CLASES PARA LOS DATOS (MODELOS) ---

public class Usuario
{
    public int id { get; set; }
    public string name { get; set; }
    public string email { get; set; }
    public Company company { get; set; }

    // Lógica para sacar la inicial (Ej: Juan -> J)
    public string LetraInicial => string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1);
}

public class Company
{
    public string name { get; set; }
}