using System;
using Microsoft.Maui.Controls;

namespace SignUpApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnSubmitClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text;
            string email = EmailEntry.Text;
            string age = AgeEntry.Text;
            string mobile = MobileEntry.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(age) || string.IsNullOrWhiteSpace(mobile))
            {
                DisplayAlert("Error", "Please fill out all fields.", "OK");
            }
            else
            {
                DisplayAlert("Success", $"Welcome, {name}!\nYour details have been submitted.", "OK");
            }
        }
    }
}
