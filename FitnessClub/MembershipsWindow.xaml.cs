using System.Windows;
using FitnessClub.Models;
using System.Data.Entity;
using System.Linq;
using System.Data.Entity;
using System.Linq;

namespace FitnessClub
{
    public partial class MembershipsWindow : Window
    {
        public MembershipsWindow()
        {
            InitializeComponent();
            LoadMemberships();
        }

        private void LoadMemberships()
        {
            using (var db = new FitnessClubContext())
            {
                var memberships = db.Memberships
                                    .Include(m => m.Client)
                                    .Include(m => m.MembershipType)
                                    .ToList();
                MembershipsGrid.ItemsSource = memberships;
            }
        }

        private void BackToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            // Закрываем главное окно и текущее
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow || window is MembershipsWindow)
                {
                    window.Close();
                }
            }

            // Открываем окно входа
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new MembershipEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                using (var db = new FitnessClubContext())
                {
                    db.Memberships.Add(editWindow.Membership);
                    db.SaveChanges();
                }
                LoadMemberships();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MembershipsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите абонемент для редактирования");
                return;
            }

            var selected = (Membership)MembershipsGrid.SelectedItem;

            // Загружаем полный объект с связями
            using (var db = new FitnessClubContext())
            {
                var membership = db.Memberships
                    .Include(m => m.Client)
                    .Include(m => m.MembershipType)
                    .FirstOrDefault(m => m.Id == selected.Id);

                var editWindow = new MembershipEditWindow(membership);
                if (editWindow.ShowDialog() == true)
                {
                    db.Entry(membership).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    LoadMemberships();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MembershipsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите абонемент для удаления");
                return;
            }

            var result = MessageBox.Show("Удалить абонемент?", "Подтверждение",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var selected = (Membership)MembershipsGrid.SelectedItem;

                using (var db = new FitnessClubContext())
                {
                    db.Entry(selected).State = System.Data.Entity.EntityState.Deleted;
                    db.SaveChanges();
                }
                LoadMemberships();
            }
        }
    }
}
