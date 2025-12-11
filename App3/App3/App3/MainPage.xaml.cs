using System;
using Xamarin.Forms;

namespace App3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void VerificarEdad_Clicked(object sender, EventArgs e)
        {
            // Limpiamos los resultados anteriores al hacer clic
            ResultadoIconoLabel.Text = "";
            ResultadoLabel.Text = "";

            bool conversionExitosa = int.TryParse(EdadEntry.Text, out int edad);

            if (!conversionExitosa)
            {
                ResultadoIconoLabel.Text = "⚠️";
                ResultadoLabel.Text = "Por favor, escribe una edad válida.";
                ResultadoIconoLabel.TextColor = Color.OrangeRed;
                return;
            }

            if (edad >= 18)
            {
                ResultadoIconoLabel.Text = "✅";
                ResultadoLabel.Text = $"Tienes {edad} años. Eres mayor de edad.";
                ResultadoIconoLabel.TextColor = Color.FromHex("#28a745"); // Verde
            }
            else
            {
                ResultadoIconoLabel.Text = "❌";
                ResultadoLabel.Text = $"Tienes {edad} años. Eres menor de edad.";
                ResultadoIconoLabel.TextColor = Color.Red;
            }
        }
    }
}