using System;
using System.Linq;
using System.Windows;
using FitnessClub.Models;

namespace FitnessClub
{
    public partial class VisitEditWindow : Window
    {
        public Visit Visit { get; private set; }

        public VisitEditWindow(Visit visit = null)
        {
            InitializeComponent();
            LoadClients();

            if (visit != null)
            {
                Visit = visit;
                ClientComboBox.SelectedValue = visit.ClientId;
                VisitDatePicker.SelectedDate = visit.VisitTime.Date;
                VisitTimeBox.Text = visit.VisitTime.ToString("HH:mm");
            }
            else
            {
                Visit = new Visit();
                VisitDatePicker.SelectedDate = DateTime.Today;
                VisitTimeBox.Text = DateTime.Now.ToString("HH:mm");
            }
        }

        private void LoadClients()
        {
            using (var db = new FitnessClubContext())
            {
                ClientComboBox.ItemsSource = db.Clients.ToList();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка выбора клиента
            if (ClientComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }

            // Проверка даты
            if (!VisitDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату");
                return;
            }

            // Проверка времени
            if (!TimeSpan.TryParse(VisitTimeBox.Text, out TimeSpan time))
            {
                MessageBox.Show("Введите время в формате ЧЧ:ММ (например 14:30)");
                return;
            }

            // Заполняем объект Visit
            Visit.ClientId = (int)ClientComboBox.SelectedValue;
            Visit.VisitTime = VisitDatePicker.SelectedDate.Value.Date + time;

            // Закрываем окно с успехом
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
