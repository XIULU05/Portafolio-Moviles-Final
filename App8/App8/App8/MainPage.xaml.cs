using System;
using Xamarin.Forms;

namespace App8
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Este es el ÚNICO manejador de eventos para los 4 botones de operación.
        private void OnOperationClicked(object sender, EventArgs e)
        {
            // 1. VARIABLES: Obtenemos el operador del botón presionado.
            Button button = (Button)sender;
            string operacion = button.Text;

            // 2. VARIABLES: Intentamos convertir el texto de los Entry a números (double).
            bool esNum1Valido = double.TryParse(num1Entry.Text, out double n1);
            bool esNum2Valido = double.TryParse(num2Entry.Text, out double n2);

            // 3. IF: Usamos un 'if' para validar que AMBAS entradas sean números válidos.
            if (esNum1Valido && esNum2Valido)
            {
                // 4. SWITCH: Usamos el 'switch' para decidir qué hacer según el operador.
                switch (operacion)
                {
                    case "+":
                        // 5. OPERADORES: Usamos el operador de suma.
                        resultadoLabel.Text = $"Resultado: {n1 + n2}";
                        break;

                    case "-":
                        // 5. OPERADORES: Usamos el operador de resta.
                        resultadoLabel.Text = $"Resultado: {n1 - n2}";
                        break;

                    case "*":
                        // 5. OPERADORES: Usamos el operador de multiplicación.
                        resultadoLabel.Text = $"Resultado: {n1 * n2}";
                        break;

                    case "/":
                        // 6. OPERADOR TERNARIO (y un 'if' implícito):
                        // Esta es la forma más limpia de hacer un 'if' de división por cero.
                        // (condición) ? (si es verdadero) : (si es falso)
                        resultadoLabel.Text = (n2 != 0)
                                            ? $"Resultado: {n1 / n2}"
                                            : "Error: No se puede dividir por cero";
                        break;
                }
            }
            else
            {
                // Si el 'if' inicial falla, mostramos este error.
                resultadoLabel.Text = "Error: Ingrese números válidos en ambos campos.";
            }
        }
    }
}