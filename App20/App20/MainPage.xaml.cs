namespace App20;

public partial class MainPage : ContentPage
{
    private Dictionary<string, AnimalInfo> _datos = new Dictionary<string, AnimalInfo>();
    private bool _animarScroll = true;

    public MainPage()
    {
        InitializeComponent();
        CargarDatos();
        ActualizarVista("León");

        // Iniciar la animación corregida
        IniciarAnimacionScroll();
    }

    private void CargarDatos()
    {
        // --- 1. ANIMALES (Descripciones Normales) ---
        _datos.Add("León", new AnimalInfo
        {
            Nombre = "LEÓN",
            Cientifico = "Panthera leo",
            Imagen = "leon.png",
            Descripcion = "El león es un mamífero carnívoro de la familia de los félidos. Conocido como el rey de la selva, vive en manadas y es uno de los depredadores más grandes de África.",
            ColorTema = Color.FromArgb("#1B5E20")
        });

        _datos.Add("Elefante", new AnimalInfo
        {
            Nombre = "ELEFANTE",
            Cientifico = "Loxodonta",
            Imagen = "elefante.png",
            Descripcion = "El elefante africano es el animal terrestre más grande del mundo. Sus enormes orejas le ayudan a irradiar calor y su trompa es una herramienta versátil.",
            ColorTema = Color.FromArgb("#1B5E20")
        });

        _datos.Add("Jirafa", new AnimalInfo
        {
            Nombre = "JIRAFA",
            Cientifico = "Giraffa",
            Imagen = "jirafa.png",
            Descripcion = "La jirafa es el animal terrestre más alto existente. Habita en África y se caracteriza por su largo cuello y sus largas patas.",
            ColorTema = Color.FromArgb("#1B5E20")
        });

        _datos.Add("Pingüino", new AnimalInfo
        {
            Nombre = "PINGÜINO",
            Cientifico = "Spheniscidae",
            Imagen = "pinguino.png",
            Descripcion = "Los pingüinos son aves marinas no voladoras. Viven casi exclusivamente en el hemisferio sur y son excelentes nadadores.",
            ColorTema = Color.FromArgb("#01579B")
        });

        // --- 2. STAFF CIENTÍFICO (Anime) ---
        _datos.Add("Dr. Aizen", new AnimalInfo
        {
            Nombre = "DR. AIZEN",
            Cientifico = "Director General",
            Imagen = "aizen.png",
            Descripcion = "Jefe del laboratorio. Supervisa la evolución artificial. Intelecto superior.",
            ColorTema = Color.FromArgb("#212121")
        });

        _datos.Add("Prof. Gojo", new AnimalInfo
        {
            Nombre = "PROF. GOJO",
            Cientifico = "Jefe de Seguridad",
            Imagen = "gojo.png",
            Descripcion = "Encargado de la contención. Su visión especial le permite analizar estructuras moleculares al instante.",
            ColorTema = Color.FromArgb("#2962FF")
        });

        _datos.Add("Dir. Sukuna", new AnimalInfo
        {
            Nombre = "DIR. SUKUNA",
            Cientifico = "Especialista Anatomía",
            Imagen = "sukuna.png",
            Descripcion = "Consultor externo en disección y regeneración celular. Experto en toxicología.",
            ColorTema = Color.FromArgb("#D50000")
        });

        _datos.Add("Goku", new AnimalInfo
        {
            Nombre = "SON GOKU",
            Cientifico = "Investigador de Campo",
            Imagen = "goku.png",
            Descripcion = "Experto en recolección de muestras en entornos extremos. Resistencia física ilimitada.",
            ColorTema = Color.FromArgb("#FF9800")
        });
    }

    private void OnAnimalSelected(object sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            string key = btn.Text;
            if (_datos.ContainsKey(key)) ActualizarVista(key);
        }
    }

    private async void ActualizarVista(string key)
    {
        var data = _datos[key];

        await Task.WhenAll(ImgAnimal.FadeTo(0, 100), LblNombre.FadeTo(0, 100));

        ImgAnimal.Source = data.Imagen;
        LblNombre.Text = data.Nombre;
        LblCientifico.Text = data.Cientifico;
        LblDescripcion.Text = data.Descripcion;

        // Restauramos el color del nombre según el personaje/animal
        LblNombre.TextColor = data.ColorTema;

        await Task.WhenAll(ImgAnimal.FadeTo(1, 250), LblNombre.FadeTo(1, 250));
    }

    private async void OnSpeakClicked(object sender, EventArgs e)
    {
        try { await TextToSpeech.Default.SpeakAsync(LblDescripcion.Text); }
        catch { }
    }

    // --- ANIMACIÓN PING-PONG CORREGIDA ---
    private async void IniciarAnimacionScroll()
    {
        await Task.Delay(1500); // Espera inicial

        Task.Run(async () =>
        {
            bool moviendoDerecha = true;
            double velocidad = 1.5;

            while (_animarScroll)
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    if (TopScrollView != null)
                    {
                        // Calculamos el límite del scroll
                        double maxScroll = TopScrollView.ContentSize.Width - TopScrollView.Width;

                        if (maxScroll > 0)
                        {
                            double currentX = TopScrollView.ScrollX;

                            if (moviendoDerecha)
                            {
                                if (currentX < maxScroll)
                                {
                                    await TopScrollView.ScrollToAsync(currentX + velocidad, 0, false);
                                }
                                else
                                {
                                    moviendoDerecha = false; // Chocó, cambia a izquierda
                                    await Task.Delay(1500); // Pausa en el borde
                                }
                            }
                            else // Moviendo a Izquierda
                            {
                                if (currentX > 0)
                                {
                                    await TopScrollView.ScrollToAsync(currentX - velocidad, 0, false);
                                }
                                else
                                {
                                    moviendoDerecha = true; // Chocó, cambia a derecha
                                    await Task.Delay(1500); // Pausa en el inicio
                                }
                            }
                        }
                    }
                });
                // Velocidad del bucle
                await Task.Delay(20);
            }
        });
    }

    protected override void OnDisappearing() { base.OnDisappearing(); _animarScroll = false; }
}

public class AnimalInfo
{
    public string Nombre { get; set; }
    public string Cientifico { get; set; }
    public string Imagen { get; set; }
    public string Descripcion { get; set; }
    public Color ColorTema { get; set; }
}