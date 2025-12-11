using System;
using System.Text;
using Xamarin.Forms;

namespace App6
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnGeneratePrimesClicked(object sender, EventArgs e)
        {
            var stringBuilder = new StringBuilder();

            // PREPARACIÓN: Iniciamos el número que vamos a comprobar.
            int numberToCheck = 1;

            // BUCLE DO-WHILE: Se ejecutará al menos una vez, y continuará
            // MIENTRAS el número a comprobar sea menor o igual a 100.
            do
            {
                int divisorCount = 0;

                // Para cada 'numberToCheck', usamos un bucle FOR para encontrar
                // cuántos divisores tiene.
                for (int i = 1; i <= numberToCheck; i++)
                {
                    // Si el residuo de la división es 0, encontramos un divisor.
                    if (numberToCheck % i == 0)
                    {
                        divisorCount++;
                    }
                }

                // Un número primo tiene EXACTAMENTE 2 divisores (1 y él mismo).
                if (divisorCount == 2)
                {
                    stringBuilder.AppendLine(numberToCheck.ToString());
                }

                // AVANCE: ¡Importante! Incrementamos el número para la siguiente vuelta.
                numberToCheck++;

            } while (numberToCheck <= 100);

            PrimeNumbersLabel.Text = stringBuilder.ToString();
        }
    }
}