using System;
using System.Text; // Importante: Necesitamos esto para usar StringBuilder
using Xamarin.Forms;

namespace App4
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnGenerateNumbersClicked(object sender, EventArgs e)
        {
            // Usamos StringBuilder porque es mucho más eficiente 
            // para construir textos largos que ir sumando strings (+)
            var stringBuilder = new StringBuilder();

            // --- Explicación del Bucle For ---
            // 1. Inicialización: int i = 1; -> Creamos una variable 'i' que empieza en 1.
            // 2. Condición: i <= 100; -> El bucle se repetirá MIENTRAS 'i' sea menor o igual a 100.
            // 3. Iterador: i++ -> Después de cada vuelta, el valor de 'i' aumenta en 1.
            for (int i = 1; i <= 100; i++)
            {
                // En cada vuelta, agregamos el número 'i' y un salto de línea a nuestro texto.
                stringBuilder.AppendLine(i.ToString());
            }

            // Finalmente, asignamos todo el texto construido a la Label de una sola vez.
            NumbersLabel.Text = stringBuilder.ToString();
        }
    }
}