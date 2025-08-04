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
    /// Interaction logic for Statistic.xaml
    /// </summary>
    public partial class Statistic : Window
    {
        private readonly BookingService _bookingService;
        private readonly RoomService _roomService;
        private readonly CustomerService _customerService;

        public Statistic()
        {
            InitializeComponent();
            _roomService = new RoomService(new RoomRepository(new hotel_manageContext()));
            _customerService = new CustomerService(new CustomerRepository(new hotel_manageContext()));
            _bookingService = new BookingService(new BookingRepository(new hotel_manageContext()));

            LoadRooms();
            LoadCustomers(); // Tải danh sách khách hàng
            LoadBookings(); // Tải danh sách đặt phòng
            LoadStatistics(); // Tải số liệu thống kê
        }

        private void LoadBookings()
        {
            var bookings = _bookingService.GetBookings();

        }

        private void LoadCustomers()
        {
            var customers = _customerService.GetCustomers(); // Giả sử bạn đã tạo phương thức này trong CustomerService

        }

        private void LoadRooms()
        {
            var rooms = _roomService.GetRooms(); // Giả sử bạn đã tạo phương thức này trong RoomService

        }

        private void LoadStatistics()
        {
            // Tính số lượng khách hàng, đặt phòng, phòng và tổng tiền
            var totalCustomers = _customerService.GetCustomers().Count();
            var totalBookings = _bookingService.GetBookings().Count();
            var totalRooms = _roomService.GetRooms().Count();
            var totalPrice = _bookingService.GetBookings().Sum(b => b.TotalPrice);

            // Hiển thị lên TextBox
            txtTotalCustomers.Text = totalCustomers.ToString();
            txtTotalBookings.Text = totalBookings.ToString();
            txtTotalRooms.Text = totalRooms.ToString();
            txtTotalPriceAll.Text = totalPrice.ToString(); // Định dạng tiền tệ
        }

        private void btnBookingManage_Click(object sender, RoutedEventArgs e)
        {
            var bookingManagement = new BookingManage();
            bookingManagement.Show();
            this.Close(); // Close current window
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

        private void btnGenerateReport_Click(object sender, RoutedEventArgs e)
        {
            // Implement report generation logic here
            MessageBox.Show("Report generated for the selected date range.");
        }
    }
}
