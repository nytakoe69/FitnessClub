using System.Windows;
using FitnessClub.Models;
using System.Data.Entity;
using System.Linq;

namespace FitnessClub
{
    public partial class VisitsWindow : Window
    {
        public VisitsWindow()
        {
            InitializeComponent();
            LoadVisits();
        }

        // Загружает список посещений из AppData
        private void LoadVisits()
        {
            using (var db = new FitnessClubContext())
            {
                var visits = db.Visits
                               .Include(v => v.Client)
                               .Include(v => v.Membership)
                               .ToList();
                VisitsGrid.ItemsSource = visits;
            }
        }

        // Кнопка "В меню" — просто закрывает текущее окно
        private void BackToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Кнопка "Выход" — закрывает главное окно и текущее, открывает окно входа
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow || window is VisitsWindow)
                {
                    window.Close();
                }
            }

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new VisitEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                using (var db = new FitnessClubContext())
                {
                    db.Visits.Add(editWindow.Visit);
                    db.SaveChanges();
                }
                LoadVisits();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (VisitsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите посещение для редактирования");
                return;
            }

            var selected = (Visit)VisitsGrid.SelectedItem;

            using (var db = new FitnessClubContext())
            {
                var visit = db.Visits.Find(selected.Id);
                var editWindow = new VisitEditWindow(visit);
                if (editWindow.ShowDialog() == true)
                {
                    db.Entry(visit).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    LoadVisits();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (VisitsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите посещение для удаления");
                return;
            }

            var result = MessageBox.Show("Удалить посещение?", "Подтверждение",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var selected = (Visit)VisitsGrid.SelectedItem;

                using (var db = new FitnessClubContext())
                {
                    db.Entry(selected).State = System.Data.Entity.EntityState.Deleted;
                    db.SaveChanges();
                }
                LoadVisits();
            }
        }
    }
}