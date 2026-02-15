using FitnessClub.Models;
using System;
using System.Linq;
using System.Windows;
using System.Linq;

namespace FitnessClub
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            using (var db = new FitnessClubContext())
            {
                var user = db.Users
                             .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user != null)
                {
                    AppData.CurrentUser = user; // пока оставим, но позже уберём AppData

                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    ErrorText.Text = "Неверный логин или пароль";
                }
            }
        }
    }
}
