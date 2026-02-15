using System.Windows;
using FitnessClub.Models;

namespace FitnessClub
{
    public partial class TrainerEditWindow : Window
    {
        public Trainer Trainer { get; private set; }

        public TrainerEditWindow(Trainer trainer = null)
        {
            InitializeComponent();

            if (trainer != null)
            {
                Trainer = trainer;
                FullNameBox.Text = trainer.FullName;
                SpecializationBox.Text = trainer.Specialization;
                PhoneBox.Text = trainer.Phone;
                EmailBox.Text = trainer.Email;
            }
            else
            {
                Trainer = new Trainer();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                MessageBox.Show("Введите ФИО тренера");
                return;
            }

            Trainer.FullName = FullNameBox.Text.Trim();
            Trainer.Specialization = SpecializationBox.Text.Trim();
            Trainer.Phone = PhoneBox.Text.Trim();
            Trainer.Email = EmailBox.Text.Trim();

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