
using HotelManagementPRN212.dal;
using HotelManagementPRN212.Models;
using HotelManagementPRN212.service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HotelManagementPRN212
{
    /// <summary>
    /// Interaction logic for CustomerManage.xaml
    /// </summary>
    public partial class CustomerManage : Window
    {
        private readonly CustomerService _customerService;
        private List<Customer> _customers;

        public CustomerManage()
        {
            InitializeComponent();
            _customerService = new CustomerService(new CustomerRepository(new Models.hotel_manageContext()));
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            _customers = _customerService.GetCustomers();
            dataGridCustomers.ItemsSource = _customers;
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string name = txtSearchName.Text;
            string email = txtSearchEmail.Text;
            var filteredCustomers = _customerService.SearchCustomers(name, email);
            dataGridCustomers.ItemsSource = filteredCustomers;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var customer = new Customer
            {
                Name = txtName.Text,
                Email = txtEmail.Text,
                PhoneNumber = txtPhone.Text
            };

            _customerService.AddCustomer(customer);
            LoadCustomers();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridCustomers.SelectedItem is Customer selectedCustomer)
            {
                selectedCustomer.Name = txtName.Text;
                selectedCustomer.Email = txtEmail.Text;
                selectedCustomer.PhoneNumber = txtPhone.Text;

                _customerService.UpdateCustomer(selectedCustomer);
                LoadCustomers();
                ClearInputs();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridCustomers.SelectedItem is Customer selectedCustomer)
            {
                _customerService.DeleteCustomer(selectedCustomer.CustomerId);
                LoadCustomers();
                ClearInputs();
            }
        }

        private void dataGridCustomers_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dataGridCustomers.SelectedItem is Customer selectedCustomer)
            {
                txtName.Text = selectedCustomer.Name;
                txtEmail.Text = selectedCustomer.Email;
                txtPhone.Text = selectedCustomer.PhoneNumber;
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
        }

        private void btnBookingManage_Click(object sender, RoutedEventArgs e)
        {
            var bookingManagement = new BookingManage();
            bookingManagement.Show();
            this.Close(); // Close current window
        }

        private void btnRoomManage_Click(object sender, RoutedEventArgs e)
        {
            var roomManagement = new MainWindow();
            roomManagement.Show();
            this.Close(); // Close current window
        }

        private void btnStatistic_Click(object sender, RoutedEventArgs e)
        {
            var statistic = new Statistic();
            statistic.Show();
            this.Close(); // Close current window
        }
    }
}
