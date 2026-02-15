using System.Windows;
using FitnessClub.Models;
using System.Linq;
using System.Data.Entity;
using System.Linq;

namespace FitnessClub
{
    public partial class ClientsWindow : Window
    {
        public ClientsWindow()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            using (var db = new FitnessClubContext())
            {
                var clients = db.Clients.ToList();
                ClientsGrid.ItemsSource = clients;
            }
        }

        private void BackToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            // Закрываем все окна, кроме окна входа
            foreach (Window window in Application.Current.Windows)
            {
                if (window is LoginWindow)
                    continue; // не закрываем окно входа, если оно есть
                window.Close();
            }

            // Проверяем, открыто ли уже окно входа
            bool loginWindowExists = false;
            foreach (Window window in Application.Current.Windows)
            {
                if (window is LoginWindow)
                {
                    loginWindowExists = true;
                    window.Show(); // показываем его, если оно было скрыто
                    break;
                }
            }

            // Если окна входа нет — создаём новое
            if (!loginWindowExists)
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
            }
        }
            private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new ClientEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                using (var db = new FitnessClubContext())
                {
                    db.Clients.Add(editWindow.Client);
                    db.SaveChanges();
                }
                LoadClients();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента для редактирования");
                return;
            }

            var selectedClient = (Client)ClientsGrid.SelectedItem;
            var editWindow = new ClientEditWindow(selectedClient);

            if (editWindow.ShowDialog() == true)
            {
                using (var db = new FitnessClubContext())
                {
                    db.Entry(selectedClient).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                }
                LoadClients();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента для удаления");
                return;
            }

            var result = MessageBox.Show("Удалить клиента?", "Подтверждение",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var selectedClient = (Client)ClientsGrid.SelectedItem;

                using (var db = new FitnessClubContext())
                {
                    db.Entry(selectedClient).State = System.Data.Entity.EntityState.Deleted;
                    db.SaveChanges();
                }
                LoadClients();
            }
        }
    }
    }

