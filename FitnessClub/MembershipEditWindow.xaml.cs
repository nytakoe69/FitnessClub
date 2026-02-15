using System;
using System.Linq;
using System.Windows;
using FitnessClub.Models;

namespace FitnessClub
{
    public partial class MembershipEditWindow : Window
    {
        public Membership Membership { get; private set; }

        public MembershipEditWindow(Membership membership = null)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (membership != null)
            {
                Membership = membership;
                ClientComboBox.SelectedValue = membership.ClientId;
                MembershipTypeComboBox.SelectedValue = membership.MembershipTypeId;
                StartDatePicker.SelectedDate = membership.StartDate;
                EndDatePicker.SelectedDate = membership.EndDate;
                PriceBox.Text = membership.Price.ToString();
            }
            else
            {
                Membership = new Membership();
                StartDatePicker.SelectedDate = DateTime.Today;
                EndDatePicker.SelectedDate = DateTime.Today.AddMonths(1);
            }
        }

        private void LoadComboBoxes()
        {
            using (var db = new FitnessClubContext())
            {
                ClientComboBox.ItemsSource = db.Clients.ToList();
                MembershipTypeComboBox.ItemsSource = db.MembershipTypes.ToList();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }

            if (MembershipTypeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип абонемента");
                return;
            }

            if (!StartDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату начала");
                return;
            }

            if (!EndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату окончания");
                return;
            }

            if (!decimal.TryParse(PriceBox.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            Membership.ClientId = (int)ClientComboBox.SelectedValue;
            Membership.MembershipTypeId = (int)MembershipTypeComboBox.SelectedValue;
            Membership.StartDate = StartDatePicker.SelectedDate.Value;
            Membership.EndDate = EndDatePicker.SelectedDate.Value;
            Membership.Price = price;
            Membership.StatusId = 1; // активен по умолчанию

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