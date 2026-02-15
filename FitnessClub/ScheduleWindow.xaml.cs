using System.Windows;
using FitnessClub.Models;
using System.Data.Entity;
using System.Linq;
using System.Data.Entity;
using System.Linq;

namespace FitnessClub
{
    public partial class ScheduleWindow : Window
    {
        public ScheduleWindow()
        {
            InitializeComponent();
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            using (var db = new FitnessClubContext())
            {
                var schedules = db.WorkoutSchedules
                                  .Include(s => s.Trainer)
                                  .Include(s => s.WorkoutType)
                                  .ToList();
                ScheduleGrid.ItemsSource = schedules;
            }
        }

        private void BackToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow || window is ScheduleWindow)
                {
                    window.Close();
                }
            }

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new ScheduleEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                using (var db = new FitnessClubContext())
                {
                    db.WorkoutSchedules.Add(editWindow.Schedule);
                    db.SaveChanges();
                }
                LoadSchedule();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите занятие для редактирования");
                return;
            }

            var selected = (WorkoutSchedule)ScheduleGrid.SelectedItem;

            using (var db = new FitnessClubContext())
            {
                var schedule = db.WorkoutSchedules.Find(selected.Id);
                var editWindow = new ScheduleEditWindow(schedule);
                if (editWindow.ShowDialog() == true)
                {
                    db.Entry(schedule).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    LoadSchedule();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите занятие для удаления");
                return;
            }

            var result = MessageBox.Show("Удалить занятие?", "Подтверждение",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var selected = (WorkoutSchedule)ScheduleGrid.SelectedItem;

                using (var db = new FitnessClubContext())
                {
                    db.Entry(selected).State = System.Data.Entity.EntityState.Deleted;
                    db.SaveChanges();
                }
                LoadSchedule();
            }
        }
    }
}
