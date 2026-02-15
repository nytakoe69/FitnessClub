using System;
using System.Windows;
using FitnessClub.Models;

namespace FitnessClub
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            if (AppData.CurrentUser != null)
            {
                UserInfoText.Text = $"Вы вошли как: {AppData.CurrentUser.FullName} ({AppData.CurrentUser.RoleName})";
            }
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            ClientsWindow clientsWindow = new ClientsWindow();
            clientsWindow.ShowDialog();
        }

        private void MembershipsButton_Click(object sender, RoutedEventArgs e)
        {
            MembershipsWindow membershipsWindow = new MembershipsWindow();
            membershipsWindow.ShowDialog();
        }

        private void VisitsButton_Click(object sender, RoutedEventArgs e)
        {
            VisitsWindow visitsWindow = new VisitsWindow();
            visitsWindow.ShowDialog();
        }

        private void ScheduleButton_Click(object sender, RoutedEventArgs e)
        {
            ScheduleWindow scheduleWindow = new ScheduleWindow();
            scheduleWindow.ShowDialog();
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            ReportsWindow reportsWindow = new ReportsWindow();
            reportsWindow.ShowDialog();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void TrainersButton_Click(object sender, RoutedEventArgs e)
        {
            TrainersWindow trainersWindow = new TrainersWindow();
            trainersWindow.ShowDialog();
        }

        private void ChangeUserButton_Click(object sender, RoutedEventArgs e)
        {
            // Скрываем главное окно, а не закрываем
            this.Hide();

            // Открываем окно входа
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
