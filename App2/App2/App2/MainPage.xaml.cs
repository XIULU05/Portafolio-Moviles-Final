using System;
using Xamarin.Forms;

namespace App2
{
    public partial class MainPage : ContentPage
    {
        // --- Variables de Clase ---
        int contador = 0;
        const double PI = 3.1416;
        readonly string appName = "DEMO XAMARIN VARIABLES";

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnIncrementarClicked(object sender, EventArgs e)
        {
            contador++;
            // DESPUÉS:
            lblContador.Text = contador.ToString(); ;
        }

        private void OnMostrarLocalesClicked(object sender, EventArgs e)
        {
            // --- Variables Locales ---
            int edad = 25;
            string nombre = "Juan";
            bool activo = true;
            double precio = 99.9;

            lblResultado.Text =
                $"App: {appName}\n" +
                $"Constante PI: {PI}\n" +
                $"Nombre: {nombre}, Edad: {edad}, Activo: {activo}, Precio: {precio}";
        }
    }
}