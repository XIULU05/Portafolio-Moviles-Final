namespace App12;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // ANIMACIÓN DE HUNDIMIENTO
    private async Task AnimateClick(Border border)
    {
        // Se hunde (reduce tamaño)
        await border.ScaleTo(0.92, 80, Easing.CubicOut);
        // Rebota suavemente al tamaño original
        await border.ScaleTo(1.0, 120, Easing.SpringOut);
    }

    // --- EVENTOS ---

    private async void OnHtmlClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((Border)sender);
        await Browser.Default.OpenAsync("https://developer.mozilla.org/es/docs/Web/HTML", BrowserLaunchMode.SystemPreferred);
    }

    private async void OnCssClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((Border)sender);
        await Browser.Default.OpenAsync("https://developer.mozilla.org/es/docs/Web/CSS", BrowserLaunchMode.SystemPreferred);
    }

    private async void OnJsClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((Border)sender);
        await Browser.Default.OpenAsync("https://developer.mozilla.org/es/docs/Web/JavaScript", BrowserLaunchMode.SystemPreferred);
    }

    private async void OnCSharpClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((Border)sender);
        await Browser.Default.OpenAsync("https://learn.microsoft.com/es-es/dotnet/csharp/", BrowserLaunchMode.SystemPreferred);
    }

    private async void OnPythonClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((Border)sender);
        await Browser.Default.OpenAsync("https://www.python.org/", BrowserLaunchMode.SystemPreferred);
    }

    private async void OnReactClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((Border)sender);
        await Browser.Default.OpenAsync("https://es.react.dev/", BrowserLaunchMode.SystemPreferred);
    }

    private async void OnSqlClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((Border)sender);
        await Browser.Default.OpenAsync("https://learn.microsoft.com/es-es/sql/", BrowserLaunchMode.SystemPreferred);
    }

    private async void OnGitHubClicked(object sender, TappedEventArgs e)
    {
        await AnimateClick((Border)sender);
        await Browser.Default.OpenAsync("https://github.com/", BrowserLaunchMode.SystemPreferred);
    }
}