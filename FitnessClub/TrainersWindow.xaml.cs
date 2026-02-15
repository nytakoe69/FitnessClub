using System.Data.Entity;
using System.Linq;
using System.Windows;
using FitnessClub.Models;

namespace FitnessClub
{
    public partial class TrainersWindow : Window
    {
        public TrainersWindow()
        {
            InitializeComponent();
            LoadTrainers();
        }

        private void LoadTrainers()
        {
            using (var db = new FitnessClubContext())
            {
                TrainersGrid.ItemsSource = db.Trainers.ToList();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new TrainerEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                using (var db = new FitnessClubContext())
                {
                    db.Trainers.Add(editWindow.Trainer);
                    db.SaveChanges();
                }
                LoadTrainers();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (TrainersGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите тренера для редактирования");
                return;
            }

            var selected = (Trainer)TrainersGrid.SelectedItem;

            using (var db = new FitnessClubContext())
            {
                var trainer = db.Trainers.Find(selected.Id);
                var editWindow = new TrainerEditWindow(trainer);
                if (editWindow.ShowDialog() == true)
                {
                    db.Entry(trainer).State = EntityState.Modified;
                    db.SaveChanges();
                    LoadTrainers();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (TrainersGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите тренера для удаления");
                return;
            }

            var result = MessageBox.Show("Удалить тренера?", "Подтверждение",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var selected = (Trainer)TrainersGrid.SelectedItem;

                using (var db = new FitnessClubContext())
                {
                    db.Entry(selected).State = EntityState.Deleted;
                    db.SaveChanges();
                }
                LoadTrainers();
            }
        }

        private void BackToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow || window is TrainersWindow)
                {
                    window.Close();
                }
            }

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
