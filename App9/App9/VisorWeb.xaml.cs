namespace App9;

public partial class VisorWeb : ContentPage
{
    public VisorWeb(string url)
    {
        InitializeComponent();
        Navegador.Source = url;
        // Ocultar carga cuando termine
        Navegador.Navigated += (s, e) => Cargando.IsRunning = false;
    }

    // ESTE ES EL FILTRO QUE ARREGLA EL ERROR
    private async void OnNavegadorNavigating(object sender, WebNavigatingEventArgs e)
    {
        // Si la URL es una página web normal (http o https), dejamos que cargue.
        if (e.Url.StartsWith("http") || e.Url.StartsWith("https"))
        {
            return;
        }

        // SI NO (es fb://, tiktok://, etc.), CANCELAMOS LA CARGA EN EL WEBVIEW
        // Esto evita la pantalla de error roja.
        e.Cancel = true;

        try
        {
            // Opcional: Intentamos abrir la app nativa del celular si el usuario la tiene
            await Launcher.Default.OpenAsync(e.Url);
        }
        catch
        {
            // Si no tiene la app instalada, no hacemos nada y nos quedamos en la web
        }
    }

    private async void AlCerrarClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}