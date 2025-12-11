using Microsoft.Maui.Controls;

namespace App9;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // 1. ANIMACIÓN DE ENTRADA (Al abrir la app)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(100);
        // Si el compilador se queja de CardProfile, asegúrate de que en el XAML tenga x:Name="CardProfile"
        if (CardProfile != null)
        {
            await CardProfile.TranslateTo(0, 0, 1000, Easing.CubicOut);
            await CardProfile.FadeTo(1, 1000, Easing.CubicOut);
        }
    }

    // 2. FUNCIÓN AUXILIAR PARA ANIMAR (Esta te faltaba)
    private async Task AnimateButton(ImageButton btn)
    {
        await btn.ScaleTo(0.8, 100, Easing.Linear);
        await btn.ScaleTo(1.0, 100, Easing.SpringOut);
    }

    // 3. EVENTOS DE LOS BOTONES (Abren el VisorWeb)

    private async void OnFacebookClicked(object sender, EventArgs e)
    {
        await AnimateButton((ImageButton)sender);
        await Navigation.PushModalAsync(new VisorWeb("https://web.facebook.com/robertyunior.santanafermin.1/"));
    }

    private async void OnInstagramClicked(object sender, EventArgs e)
    {
        await AnimateButton((ImageButton)sender);
        await Navigation.PushModalAsync(new VisorWeb("https://www.instagram.com/roberts__art/"));
    }

    private async void OnTikTokClicked(object sender, EventArgs e)
    {
        await AnimateButton((ImageButton)sender);
        await Navigation.PushModalAsync(new VisorWeb("https://www.tiktok.com/@robert_santana0510?is_from_webapp=1&sender_device=pc"));
    }

    private async void OnTwitterClicked(object sender, EventArgs e)
    {
        await AnimateButton((ImageButton)sender);
        // Twitter suele dar problemas en visores web, pero probemos
        await Navigation.PushModalAsync(new VisorWeb("https://twitter.com/"));
    }

    private async void OnYouTubeClicked(object sender, EventArgs e)
    {
        await AnimateButton((ImageButton)sender);
        await Navigation.PushModalAsync(new VisorWeb("https://www.youtube.com/@Robert-Santana0510"));
    }
}