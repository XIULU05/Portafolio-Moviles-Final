using System.Collections.ObjectModel;

using System.Text.Json;

using System.Text.Json.Serialization;



namespace App14;



public partial class MainPage : ContentPage

{

    private const string UrlJson = "https://raw.githubusercontent.com/JUANCITOPENA/ARCHIVO_JSON_FOTOS_AUTOS_CLASE/refs/heads/main/vehiculos.json";



    private List<VehiculoViewModel> _todosLosVehiculos = new();

    public ObservableCollection<VehiculoViewModel> VehiculosVisibles { get; set; } = new();



    public MainPage()

    {

        InitializeComponent();

        ListaVehiculos.ItemsSource = VehiculosVisibles;

        CargarDatosHibridos();

    }



    private async void CargarDatosHibridos()

    {

        IndicadorCarga.IsRunning = true;

        IndicadorCarga.IsVisible = true;



        var misAutos = new List<Vehiculo>

        {

            new Vehiculo { Marca = "Bugatti", Modelo = "Chiron", Imagen = "bugatti.png", LogoMarca = "logo_bugatti.png", Motor = "W16 8.0L", Combustible = "Gasolina", Existencia = 1, Precio_Venta = 3800000, Tipo = "Hypercar", Caracteristicas = "Velocidad punta 440km/h" },

            new Vehiculo { Marca = "Koenigsegg", Modelo = "Agera R", Imagen = "agera.png", LogoMarca = "logo_koenigsegg.png", Motor = "V8 Twin-Turbo", Combustible = "Biofuel", Existencia = 3, Precio_Venta = 2500000, Tipo = "Hypercar", Caracteristicas = "Récord mundial 0-300-0" },

            new Vehiculo { Marca = "McLaren", Modelo = "P1", Imagen = "mclaren.png", LogoMarca = "logo_mclaren.png", Motor = "V8 Hybrid", Combustible = "Híbrido", Existencia = 0, Precio_Venta = 1150000, Tipo = "Superdeportivo", Caracteristicas = "Aerodinámica activa" },

            new Vehiculo { Marca = "Lamborghini", Modelo = "Aventador", Imagen = "aventador.png", LogoMarca = "logo_lamborghini.png", Motor = "V12 Atmo", Combustible = "Gasolina", Existencia = 2, Precio_Venta = 517000, Tipo = "Superdeportivo", Caracteristicas = "V12 Aspiración Natural" },

            new Vehiculo { Marca = "Ferrari", Modelo = "LaFerrari", Imagen = "ferrari.png", LogoMarca = "logo_ferrari.png", Motor = "V12 Hybrid", Combustible = "Híbrido", Existencia = 1, Precio_Venta = 2200000, Tipo = "Hypercar", Caracteristicas = "Tecnología F1 KERS" },

            new Vehiculo { Marca = "Mercedes", Modelo = "AMG GT", Imagen = "amg_gt.png", LogoMarca = "logo_mercedes.png", Motor = "V8 Biturbo", Combustible = "Gasolina", Existencia = 5, Precio_Venta = 325000, Tipo = "Deportivo", Caracteristicas = "Black Series Track Focused" },

            new Vehiculo { Marca = "Chevrolet", Modelo = "Corvette C8", Imagen = "corvette.png", LogoMarca = "logo_chevrolet.png", Motor = "V8 LT6", Combustible = "Gasolina", Existencia = 10, Precio_Venta = 105000, Tipo = "Deportivo", Caracteristicas = "Motor Central Americano" },

            new Vehiculo { Marca = "Dodge", Modelo = "Challenger", Imagen = "challenger.png", LogoMarca = "logo_dodge.png", Motor = "HEMI V8", Combustible = "Gasolina", Existencia = 4, Precio_Venta = 45000, Tipo = "Muscle Car", Caracteristicas = "Puro poder americano" }

        };



        _todosLosVehiculos.AddRange(misAutos.Select(v => new VehiculoViewModel(v, true)));

        ActualizarLista(_todosLosVehiculos);



        try

        {

            using var client = new HttpClient();

            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

            var json = await client.GetStringAsync(UrlJson);

            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var datosApi = JsonSerializer.Deserialize<List<Vehiculo>>(json, opciones);



            if (datosApi != null)

            {

                foreach (var v in datosApi)

                {

                    if (!string.IsNullOrEmpty(v.Marca) && !string.IsNullOrEmpty(v.Modelo))

                    {

                        _todosLosVehiculos.Add(new VehiculoViewModel(v, false));

                    }

                }

                ActualizarLista(_todosLosVehiculos);

            }

        }

        catch (Exception ex)

        {

            System.Diagnostics.Debug.WriteLine($"Error API: {ex.Message}");

        }

        finally

        {

            IndicadorCarga.IsRunning = false;

            IndicadorCarga.IsVisible = false;

        }

    }



    private void ActualizarLista(List<VehiculoViewModel> lista)

    {

        VehiculosVisibles.Clear();

        foreach (var v in lista) VehiculosVisibles.Add(v);

    }



    private async void OnVehiculoSelected(object sender, SelectionChangedEventArgs e)

    {

        if (e.CurrentSelection.FirstOrDefault() is VehiculoViewModel auto)

        {

            await Navigation.PushModalAsync(new DetalleAuto(auto));

        }

        ((CollectionView)sender).SelectedItem = null;

    }



    private async void OnHomeClicked(object sender, TappedEventArgs e)

    {

        await DisplayAlert("Inicio", "Ya estás en el Showroom.", "OK");

    }

    private void OnBuscarClicked(object sender, TappedEventArgs e)

    {

        if (BarraBusqueda != null) BarraBusqueda.Focus();

    }

    private async void OnFavoritosClicked(object sender, TappedEventArgs e)

    {

        await DisplayAlert("Favoritos", "Tu garaje está vacío por ahora.", "OK");

    }

    private async void OnPerfilClicked(object sender, TappedEventArgs e)

    {

        await DisplayAlert("Perfil", "Usuario: Robert Santana\nStatus: VIP", "Cerrar");

    }



    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)

    {

        var texto = e.NewTextValue?.ToLower() ?? "";

        if (string.IsNullOrWhiteSpace(texto))

        {

            ActualizarLista(_todosLosVehiculos);

        }

        else

        {

            var filtrados = _todosLosVehiculos

                .Where(v => v.MarcaModelo.ToLower().Contains(texto) ||

                            v.Tipo.ToLower().Contains(texto))

                .ToList();

            ActualizarLista(filtrados);

        }

    }

}



// --- MODELOS ---



public class Vehiculo

{

    [JsonPropertyName("Marca")] public string Marca { get; set; }

    [JsonPropertyName("Modelo")] public string Modelo { get; set; }

    [JsonPropertyName("Imagen")] public string Imagen { get; set; }

    [JsonPropertyName("Logo")] public string LogoMarca { get; set; }

    [JsonPropertyName("Tipo")] public string Tipo { get; set; }

    [JsonPropertyName("Caracteristicas")] public string Caracteristicas { get; set; }

    [JsonPropertyName("Combustible")] public string Combustible { get; set; }

    [JsonPropertyName("Existencia")] public object Existencia { get; set; }

    [JsonPropertyName("Precio_Venta")] public object Precio_Venta { get; set; }

    public string Motor { get; set; }

}



public class VehiculoViewModel

{

    private Vehiculo _v;

    public bool EsLocal { get; private set; }



    public VehiculoViewModel(Vehiculo v, bool esLocal)

    {

        _v = v;

        EsLocal = esLocal;

    }



    // PROPIEDADES QUE USA DETALLEAUTO

    public string Marca => _v.Marca ?? "Desconocida";

    public string Modelo => _v.Modelo ?? "Modelo Base";

    public string MarcaModelo => $"{Marca} {Modelo}";

    public string Imagen => string.IsNullOrEmpty(_v.Imagen) ? "fondo_showroom.png" : _v.Imagen;

    public string Logo => string.IsNullOrEmpty(_v.LogoMarca) ? "icon_engine.png" : _v.LogoMarca;

    public string Tipo => _v.Tipo ?? "Exótico";

    public string Motor => _v.Motor ?? "Alto Rendimiento";

    public string Combustible => _v.Combustible ?? "Gasolina";

    public string CombustibleSimple => Combustible;

    public string ExistenciaSimple => _v.Existencia?.ToString() ?? "Disponible";



    public string PrecioFormateado

    {

        get

        {

            if (_v.Precio_Venta == null) return "Consultar";

            if (double.TryParse(_v.Precio_Venta.ToString(), out double p)) return $"US$ {p:N0}";

            return _v.Precio_Venta.ToString();

        }

    }



    public string ExistenciaFormateada

    {

        get

        {

            if (_v.Existencia == null) return "En Stock";

            return $"Stock: {_v.Existencia}";

        }

    }



    public string Caracteristicas => _v.Caracteristicas ?? "Lujo y Potencia";

}