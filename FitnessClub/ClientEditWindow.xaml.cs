using System;
using System.Windows;
using FitnessClub.Models;

namespace FitnessClub
{
    public partial class ClientEditWindow : Window
    {
        public Client Client { get; private set; }

        public ClientEditWindow(Client client = null)
        {
            InitializeComponent();

            if (client != null)
            {
                Client = client;
                FullNameBox.Text = client.FullName;
                PhoneBox.Text = client.Phone;
                EmailBox.Text = client.Email;
                if (client.BirthDate.HasValue)
                    BirthDatePicker.SelectedDate = client.BirthDate.Value;
            }
            else
            {
                Client = new Client();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                MessageBox.Show("Введите ФИО клиента");
                return;
            }

            Client.FullName = FullNameBox.Text.Trim();
            Client.Phone = PhoneBox.Text.Trim();
            Client.Email = EmailBox.Text.Trim();
            Client.BirthDate = BirthDatePicker.SelectedDate;
            Client.RegistrationDate = DateTime.Now;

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
