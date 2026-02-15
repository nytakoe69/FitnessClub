using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using FitnessClub.Models;
using System.Data.Entity;
using System.Linq;

namespace FitnessClub
{
    public partial class ReportsWindow : Window
    {
        public ReportsWindow()
        {
            InitializeComponent();
            LoadReports();
        }

        private void LoadReports()
        {
            using (var db = new FitnessClubContext())
            {
                // Общая статистика
                TotalClientsText.Text = db.Clients.Count().ToString();
                TotalMembershipsText.Text = db.Memberships.Count().ToString();
                TotalVisitsText.Text = db.Visits.Count().ToString();

                // Статистика по абонементам
                int active = db.Memberships.Count(m => m.StatusId == 1);
                int expired = db.Memberships.Count(m => m.StatusId == 3);

                ActiveMembershipsText.Text = active.ToString();
                ExpiredMembershipsText.Text = expired.ToString();

                // Посещения за сегодня
                int todayVisits = db.Visits.Count(v => DbFunctions.TruncateTime(v.VisitTime) == DateTime.Today);
                TodayVisitsText.Text = todayVisits.ToString();

                // Популярные тренировки (группировка по WorkoutType)
                var popular = db.WorkoutSchedules
                                .GroupBy(ws => ws.WorkoutType.Name)
                                .Select(g => new PopularWorkout
                                {
                                    WorkoutType = g.Key,
                                    Count = g.Count()
                                })
                                .OrderByDescending(x => x.Count)
                                .ToList();

                PopularWorkoutsGrid.ItemsSource = popular;
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new FitnessClubContext())
            {
                // Создаём новое посещение
                Visit newVisit = new Visit
                {
                    ClientId = 1, // Сидоров Алексей
                    VisitTime = DateTime.Now,
                    MembershipId = 1 // Его абонемент
                };

                // Добавляем в БД
                db.Visits.Add(newVisit);
                db.SaveChanges();

                MessageBox.Show($"Добавлено посещение в базу данных", "Информация");
            }

            // Перезагружаем отчёты
            LoadReports();
        }

        private void BackToMenuButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow || window is ReportsWindow)
                {
                    window.Close();
                }
            }

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
