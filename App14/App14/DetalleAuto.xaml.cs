namespace App14;

public partial class DetalleAuto : ContentPage
{
    public DetalleAuto(VehiculoViewModel auto)
    {
        InitializeComponent();

        ImgAuto.Source = auto.Imagen;
        ImgLogo.Source = auto.Logo;

        LblMarca.Text = auto.Marca.ToUpper();
        LblModelo.Text = auto.Modelo;
        LblPrecio.Text = auto.PrecioFormateado;

        LblMotor.Text = auto.Motor;
        LblCombustible.Text = auto.CombustibleSimple;
        LblStock.Text = auto.ExistenciaSimple;
        LblTipo.Text = auto.Tipo;
    }

    private async void OnCerrarClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}