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
    /// Interaction logic for BookingManage.xaml
    /// </summary>
    public partial class BookingManage : Window
    {
        private readonly BookingService _bookingService;
        private readonly RoomService _roomService;
        private readonly CustomerService _customerService;

        public BookingManage()
        {
            InitializeComponent();
            _roomService = new RoomService(new RoomRepository(new hotel_manageContext()));
            _customerService = new CustomerService(new CustomerRepository(new hotel_manageContext()));
            _bookingService = new BookingService(new BookingRepository(new hotel_manageContext()));

            LoadRooms();
            LoadCustomers(); // Tải danh sách khách hàng
            LoadBookings(); // Tải danh sách đặt phòng

            dataGridBookings.SelectionChanged += DataGridBookings_SelectionChanged;
        }

        private void LoadBookings()
        {
            var bookings = _bookingService.GetBookings();
            dataGridBookings.ItemsSource = bookings;
        }

        private void LoadCustomers()
        {
            var customers = _customerService.GetCustomers(); // Giả sử bạn đã tạo phương thức này trong CustomerService
            cmbCustomers.ItemsSource = customers;
            cmbCustomers.DisplayMemberPath = "Name"; // Tên hiển thị
        }

        private void LoadRooms()
        {
            var rooms = _roomService.GetRooms(); // Giả sử bạn đã tạo phương thức này trong RoomService
            cmbRooms.ItemsSource = rooms;
            cmbRooms.DisplayMemberPath = "RoomType"; // Tên hiển thị
        }

        private void btnAddBooking_Click(object sender, RoutedEventArgs e)
        {
            var selectedCustomer = (Customer)cmbCustomers.SelectedItem;
            var selectedRoom = (Room)cmbRooms.SelectedItem;

            if (selectedCustomer != null && selectedRoom != null)
            {
                var newBooking = new Booking
                {
                    CustomerId = selectedCustomer.CustomerId,
                    RoomId = selectedRoom.RoomId,
                    CheckInDate = dpCheckIn.SelectedDate.Value,
                    CheckOutDate = dpCheckOut.SelectedDate.Value,
                    TotalPrice = double.TryParse(txtTotalPrice.Text, out var price) ? price : 0
                };

                _bookingService.AddBooking(newBooking);
                LoadBookings();
                ClearInputFields();
            }
        }

        private void btnDeleteBooking_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridBookings.SelectedItem is Booking selectedBooking)
            {
                _bookingService.DeleteBooking(selectedBooking.BookingId);
                LoadBookings();
            }
        }

        private void DataGridBookings_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridBookings.SelectedItem is Booking selectedBooking)
            {
                cmbCustomers.SelectedItem = cmbCustomers.Items.Cast<Customer>().FirstOrDefault(c => c.CustomerId == selectedBooking.CustomerId);
                cmbRooms.SelectedItem = cmbRooms.Items.Cast<Room>().FirstOrDefault(r => r.RoomId == selectedBooking.RoomId);
                dpCheckIn.SelectedDate = selectedBooking.CheckInDate;
                dpCheckOut.SelectedDate = selectedBooking.CheckOutDate;
                txtTotalPrice.Text = selectedBooking.TotalPrice.ToString();
            }
        }

        private void ClearInputFields()
        {
            cmbCustomers.SelectedIndex = -1;
            cmbRooms.SelectedIndex = -1;
            dpCheckIn.SelectedDate = null;
            dpCheckOut.SelectedDate = null;
            txtTotalPrice.Clear();
        }

        private void btnCustomerManage_Click(object sender, RoutedEventArgs e)
        {
            var customerManagement = new CustomerManage();
            customerManagement.Show();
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
        private void CalculateTotalPrice(object sender, EventArgs e)
        {
            // Lấy phòng đã chọn
            var selectedRoom = (Room)cmbRooms.SelectedItem;

            // Lấy ngày check-in và check-out
            var checkInDate = dpCheckIn.SelectedDate;
            var checkOutDate = dpCheckOut.SelectedDate;

            if (selectedRoom != null && checkInDate.HasValue && checkOutDate.HasValue)
            {
                // Tính số ngày giữa check-in và check-out
                double numberOfDays = (checkOutDate.Value - checkInDate.Value).TotalDays;

                if (numberOfDays > 0)
                {
                    // Tính tổng giá nếu Price không null
                    if (selectedRoom.Price.HasValue)
                    {
                        double totalPrice = numberOfDays * selectedRoom.Price.Value;
                        txtTotalPrice.Text = totalPrice.ToString(); // Gán trực tiếp mà không định dạng
                    }
                    else
                    {
                        txtTotalPrice.Clear();
                    }
                }
                else
                {
                    txtTotalPrice.Clear(); // Nếu khoảng thời gian không hợp lệ
                }
            }
            else
            {
                txtTotalPrice.Clear(); // Nếu không chọn phòng hoặc ngày
            }
        }

        private void CalculateTotalPrice(object sender, SelectionChangedEventArgs e)
        {

        }
    }

}
