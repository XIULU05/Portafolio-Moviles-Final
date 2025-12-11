using System;
using Xamarin.Forms;

// 1. Revisa que el 'namespace' sea el correcto (App3).
namespace App3
{
    // 2. Asegúrate de que la clase sea 'public partial class' y tenga el nombre correcto.
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        // Tu método Login_Clicked va aquí...
        private async void Login_Clicked(object sender, EventArgs e)
        {
            const string correctUser = "admin";
            const string correctPassword = "123";

            string userInput = UserEntry.Text;
            string passwordInput = PasswordEntry.Text;

            if (userInput == correctUser && passwordInput == correctPassword)
            {
                Application.Current.MainPage = new MainPage();
            }
            else
            {
                LoginResultLabel.Text = "❌ Usuario o contraseña incorrectos.";
                LoginResultLabel.TextColor = Color.Red;
            }
        }
    }
}