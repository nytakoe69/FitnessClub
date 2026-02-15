using System;
using System.Linq;
using System.Windows;
using FitnessClub.Models;

namespace FitnessClub
{
    public partial class ScheduleEditWindow : Window
    {
        public WorkoutSchedule Schedule { get; private set; }

        public ScheduleEditWindow(WorkoutSchedule schedule = null)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (schedule != null)
            {
                Schedule = schedule;
                WorkoutTypeComboBox.SelectedValue = schedule.WorkoutTypeId;
                TrainerComboBox.SelectedValue = schedule.TrainerId;
                ScheduleDatePicker.SelectedDate = schedule.StartTime.Date;
                StartTimeBox.Text = schedule.StartTime.ToString("HH:mm");
                EndTimeBox.Text = schedule.EndTime.ToString("HH:mm");
                RoomBox.Text = schedule.RoomNumber.ToString();
                MaxParticipantsBox.Text = schedule.MaxParticipants.ToString();
            }
            else
            {
                Schedule = new WorkoutSchedule();
                ScheduleDatePicker.SelectedDate = DateTime.Today;
            }
        }

        private void LoadComboBoxes()
        {
            using (var db = new FitnessClubContext())
            {
                WorkoutTypeComboBox.ItemsSource = db.WorkoutTypes.ToList();
                TrainerComboBox.ItemsSource = db.Trainers.ToList();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка выбора типа тренировки
            if (WorkoutTypeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип тренировки");
                return;
            }

            // Проверка выбора тренера
            if (TrainerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тренера");
                return;
            }

            // Проверка даты
            if (!ScheduleDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату");
                return;
            }

            // Проверка времени начала
            if (!TimeSpan.TryParse(StartTimeBox.Text, out TimeSpan startTime))
            {
                MessageBox.Show("Введите время начала в формате ЧЧ:ММ");
                return;
            }

            // Проверка времени окончания
            if (!TimeSpan.TryParse(EndTimeBox.Text, out TimeSpan endTime))
            {
                MessageBox.Show("Введите время окончания в формате ЧЧ:ММ");
                return;
            }

            // Проверка номера зала
            if (!int.TryParse(RoomBox.Text, out int room))
            {
                MessageBox.Show("Введите номер зала");
                return;
            }

            // Проверка макс. участников
            if (!int.TryParse(MaxParticipantsBox.Text, out int max))
            {
                MessageBox.Show("Введите максимальное количество участников");
                return;
            }

            // Заполняем объект Schedule
            Schedule.WorkoutTypeId = (int)WorkoutTypeComboBox.SelectedValue;
            Schedule.TrainerId = (int)TrainerComboBox.SelectedValue;

            DateTime selectedDate = ScheduleDatePicker.SelectedDate.Value.Date;
            Schedule.StartTime = selectedDate + startTime;
            Schedule.EndTime = selectedDate + endTime;

            Schedule.RoomNumber = room;
            Schedule.MaxParticipants = max;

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