using HotelManagementPRN212.Models;
using System;
using System.Linq;
using System.Windows;

namespace HotelManagement
{
    public partial class CustomerWindow : Window
    {
        private Customer _currentCustomer;

        public CustomerWindow(Customer customer)
        {
            InitializeComponent();
            _currentCustomer = customer;

            LoadCustomerInfo();
            LoadAvailableRooms();
        }

        private void LoadCustomerInfo()
        {
            txtName.Text = _currentCustomer.Name;
            txtPhone.Text = _currentCustomer.PhoneNumber;
            txtEmail.Text = _currentCustomer.Email;
            txtAddress.Text = _currentCustomer.Address;
            txtPassword.Password = _currentCustomer.Password;
        }

        private void LoadAvailableRooms()
        {
            using var context = new hotel_manageContext();

            var availableRooms = context.Rooms
                .Where(r => r.Status == "ON")
                .ToList();

            cbRooms.ItemsSource = availableRooms;
        }

        private void BtnUpdateProfile_Click(object sender, RoutedEventArgs e)
        {
            using var context = new hotel_manageContext();
            var customer = context.Customers.FirstOrDefault(c => c.CustomerId == _currentCustomer.CustomerId);

            if (customer != null)
            {
                customer.Name = txtName.Text.Trim();
                customer.PhoneNumber = txtPhone.Text.Trim();
                customer.Address = txtAddress.Text.Trim();
                customer.Password = txtPassword.Password.Trim();

                context.SaveChanges();

                MessageBox.Show("Your profile has been updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                _currentCustomer = customer; // update cached customer
            }
        }

        private void BtnBookRoom_Click(object sender, RoutedEventArgs e)
        {
            if (cbRooms.SelectedItem == null)
            {
                MessageBox.Show("Please select a room!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpCheckIn.SelectedDate == null || dpCheckOut.SelectedDate == null)
            {
                MessageBox.Show("Please select both check-in and check-out dates!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var checkIn = dpCheckIn.SelectedDate.Value;
            var checkOut = dpCheckOut.SelectedDate.Value;

            if (checkOut <= checkIn)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Invalid Dates", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int days = (checkOut - checkIn).Days;
            if (days == 0) days = 1;

            int selectedRoomId = (int)cbRooms.SelectedValue;

            using var context = new hotel_manageContext();
            var room = context.Rooms.FirstOrDefault(r => r.RoomId == selectedRoomId);

            if (room == null || room.Price == null)
            {
                MessageBox.Show("Room information not found!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            double totalPrice = room.Price.Value * days;

            var booking = new Booking
            {
                CustomerId = _currentCustomer.CustomerId,
                RoomId = selectedRoomId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                TotalPrice = totalPrice
            };

            context.Bookings.Add(booking);

            // Update room status
            room.Status = "Booked";

            context.SaveChanges();

            MessageBox.Show($"Room booked successfully!\nTotal price for {days} day(s): ${totalPrice:F2}",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            LoadAvailableRooms(); // refresh
        }

    }
}
