using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace App13;

public partial class MainPage : ContentPage
{
    private const string UrlJson = "https://raw.githubusercontent.com/JUANCITOPENA/EJEMPL-O_ESTUDIANTES_JSON_VERBOS/refs/heads/main/ESTUDIANTES.json";

    private List<StudentViewModel> _todosLosEstudiantes = new();
    public ObservableCollection<StudentViewModel> EstudiantesVisibles { get; set; } = new();

    public MainPage()
    {
        InitializeComponent();
        Preferences.Remove("datos_estudiantes"); // Limpiar caché vieja
        ListaEstudiantes.ItemsSource = EstudiantesVisibles;
        CargarDatos();
    }

    private void OnBordeBusquedaTapped(object sender, TappedEventArgs e)
    {
        BarraBusqueda.Focus();
    }

    private async void CargarDatos()
    {
        IndicadorCarga.IsRunning = true;
        IndicadorCarga.IsVisible = true;

        try
        {
            string json = "";
            using var client = new HttpClient();
            json = await client.GetStringAsync(UrlJson);

            var data = JsonSerializer.Deserialize<StudentData>(json);

            if (data?.Estudiantes != null)
            {
                _todosLosEstudiantes = data.Estudiantes
                    .Select(s => new StudentViewModel(s))
                    .ToList();

                ActualizarLista(_todosLosEstudiantes);
            }
        }
        catch (Exception)
        {
            CargarDatosDePrueba();
        }
        finally
        {
            IndicadorCarga.IsRunning = false;
            IndicadorCarga.IsVisible = false;
        }
    }

    private void CargarDatosDePrueba()
    {
        // Datos falsos por si falla internet, con todos los campos
        var prueba = new List<Student>
        {
            new Student { NombreCompleto = "Juan Pérez (Offline)", Matricula = "2024-0001", Asistencia = 10, TrabajoPractico = 20, ExamenParcial = 20, ExamenFinal = 45, NotaFinal = 95, Equivalencia = "A" },
            new Student { NombreCompleto = "Carlos Ruiz (Offline)", Matricula = "2024-0003", Asistencia = 5, TrabajoPractico = 10, ExamenParcial = 10, ExamenFinal = 30, NotaFinal = 55, Equivalencia = "F" }
        };
        _todosLosEstudiantes = prueba.Select(s => new StudentViewModel(s)).ToList();
        ActualizarLista(_todosLosEstudiantes);
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var texto = e.NewTextValue?.ToLower() ?? "";
        if (string.IsNullOrWhiteSpace(texto))
        {
            ActualizarLista(_todosLosEstudiantes);
        }
        else
        {
            var filtrados = _todosLosEstudiantes
                .Where(s => s.NombreCompleto.ToLower().Contains(texto) || s.Matricula.Contains(texto))
                .ToList();
            ActualizarLista(filtrados);
        }
    }

    private void ActualizarLista(List<StudentViewModel> lista)
    {
        EstudiantesVisibles.Clear();
        foreach (var est in lista) EstudiantesVisibles.Add(est);
    }
}

// --- MODELOS COMPLETOS (Con todas las notas) ---

public class StudentData
{
    [JsonPropertyName("estudiantes")]
    public List<Student> Estudiantes { get; set; } = new();
}

public class Student
{
    [JsonPropertyName("nombre_completo")] public string NombreCompleto { get; set; } = "";
    [JsonPropertyName("matricula")] public string Matricula { get; set; } = "";

    // AGREGAMOS LAS NOTAS INDIVIDUALES
    [JsonPropertyName("asistencia")] public int Asistencia { get; set; }
    [JsonPropertyName("trabajo_practico")] public int TrabajoPractico { get; set; }
    [JsonPropertyName("examen_parcial")] public int ExamenParcial { get; set; }
    [JsonPropertyName("examen_final")] public int ExamenFinal { get; set; }

    [JsonPropertyName("nota_final")] public int NotaFinal { get; set; }
    [JsonPropertyName("equivalencia")] public string Equivalencia { get; set; } = "F";
    [JsonPropertyName("imagen")] public string Imagen { get; set; } = "https://via.placeholder.com/150";
}

public class StudentViewModel
{
    private Student _student;
    public StudentViewModel(Student student) { _student = student; }

    public string NombreCompleto => _student.NombreCompleto;
    public string Matricula => _student.Matricula;
    public string Imagen => _student.Imagen;

    // Propiedades para mostrar en la lista
    public int Asistencia => _student.Asistencia;
    public int TrabajoPractico => _student.TrabajoPractico;
    public int ExamenParcial => _student.ExamenParcial;
    public int ExamenFinal => _student.ExamenFinal;
    public int NotaFinal => _student.NotaFinal;
    public string Equivalencia => _student.Equivalencia;

    // Color dinámico para el BORDE y la LETRA
    public Color ColorEstado
    {
        get
        {
            return _student.Equivalencia switch
            {
                "A" or "B" => Color.FromArgb("#00C853"), // Verde
                "C" => Color.FromArgb("#FFD600"),        // Amarillo
                _ => Color.FromArgb("#D50000")           // Rojo
            };
        }
    }
}