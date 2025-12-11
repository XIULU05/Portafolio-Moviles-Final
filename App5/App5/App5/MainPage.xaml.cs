using System;
using System.Text;
using Xamarin.Forms;

namespace App5
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnGenerateEvenNumbersClicked(object sender, EventArgs e)
        {
            var stringBuilder = new StringBuilder();

            // 1. PREPARACIÓN: Creamos nuestro contador ANTES de empezar el bucle.
            int number = 0;

            // 2. CONDICIÓN: El bucle se ejecutará MIENTRAS el número sea menor o igual a 100.
            while (number <= 100)
            {
                // Dentro del bucle, verificamos si el número actual es par.
                // El símbolo '%' (módulo) nos da el residuo de una división.
                // Si el residuo de dividir entre 2 es 0, el número es par.
                if (number % 2 == 0)
                {
                    stringBuilder.AppendLine(number.ToString());
                }

                // 3. AVANCE: ¡CRÍTICO! Aumentamos el contador en 1.
                // Si olvidamos esta línea, el bucle sería infinito.
                number++;
            }

            // Al final, mostramos el resultado en la Label.
            EvenNumbersLabel.Text = stringBuilder.ToString();
        }
    }
}
