using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;

namespace App7
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnGenerateTablesClicked(object sender, EventArgs e)
        {
            var stringBuilder = new StringBuilder();

            // Para usar foreach, primero necesitamos una colección sobre la cual iterar.
            // Creamos una lista de números del 1 al 12.
            // Enumerable.Range(1, 12) genera esa secuencia, y .ToList() la convierte en una lista.
            List<int> tableNumbers = Enumerable.Range(1, 12).ToList();

            // --- Explicación del Bucle Foreach ---
            // Leemos esto como: "POR CADA número de tabla EN la lista tableNumbers..."
            foreach (int table in tableNumbers)
            {
                // Agregamos el encabezado para cada tabla.
                stringBuilder.AppendLine($"------ Tabla del {table} ------");

                // Podemos usar un bucle 'for' normal para los multiplicadores del 1 al 12.
                for (int multiplier = 1; multiplier <= 12; multiplier++)
                {
                    int result = table * multiplier;
                    stringBuilder.AppendLine($"{table} x {multiplier} = {result}");
                }

                // Agregamos un espacio en blanco para separar las tablas.
                stringBuilder.AppendLine();
            }

            TablesLabel.Text = stringBuilder.ToString();
        }
    }
}
