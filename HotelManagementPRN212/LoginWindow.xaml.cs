using HotelManagementPRN212;
using HotelManagementPRN212.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace HotelManagement
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private IConfigurationRoot config;

        public LoginWindow()
        {
            InitializeComponent();
            LoadAppSettings();
        }

        private void LoadAppSettings()
        {
            config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();

            // Lấy thông tin admin từ appsettings.json
            string adminEmail = config["AdminAccount:Email"];
            string adminPassword = config["AdminAccount:Password"];

            if (email == adminEmail && password == adminPassword)
            {
                MessageBox.Show("Welcome, Admin!", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);

                // ✅ Mở MainWindow thay vì AdminWindow
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();

                this.Close();
                return;
            }

            using (var context = new hotel_manageContext())
            {
                var customer = context.Customers
                    .FirstOrDefault(c => c.Email == email && c.Password == password);

                if (customer != null)
                {
                    MessageBox.Show($"Welcome, {customer.Name}!", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);

                    CustomerWindow customerWindow = new CustomerWindow(customer);
                    customerWindow.Show();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid email or password!", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}
