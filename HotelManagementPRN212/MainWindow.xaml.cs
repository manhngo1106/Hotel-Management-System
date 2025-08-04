using HotelManagementPRN212.dal;
using HotelManagementPRN212.Models;
using HotelManagementPRN212.service;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HotelManagementPRN212
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly RoomService _roomService;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize the RoomService with a repository
            _roomService = new RoomService(new RoomRepository(new hotel_manageContext()));

            // Load all rooms into the DataGrid
            LoadRooms();

            dataGridRooms.SelectionChanged += dataGridRooms_SelectionChanged;
        }

        private void LoadRooms()
        {
            var rooms = _roomService.GetRooms();
            dataGridRooms.ItemsSource = rooms;
        }

        private void btnAddRoom_Click(object sender, RoutedEventArgs e)
        {
            var newRoom = new Room
            {
                RoomType = txtRoomType.Text,
                Price = double.TryParse(txtPrice.Text, out var price) ? price : (double?)null,
                Status = txtStatus.Text
            };

            _roomService.AddRoom(newRoom);
            LoadRooms();
        }

        private void btnUpdateRoom_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridRooms.SelectedItem is Room selectedRoom)
            {
                selectedRoom.RoomType = txtRoomType.Text;
                selectedRoom.Price = double.TryParse(txtPrice.Text, out var price) ? price : (double?)null;
                selectedRoom.Status = txtStatus.Text;

                _roomService.UpdateRoom(selectedRoom);
                LoadRooms();
            }
        }

        private void btnDeleteRoom_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridRooms.SelectedItem is Room selectedRoom)
            {
                _roomService.DeleteRoom(selectedRoom.RoomId);
                LoadRooms();
            }
        }

        private void btnSearchRooms_Click(object sender, RoutedEventArgs e)
        {
            string roomType = txtRoomType.Text;
            double? price = double.TryParse(txtPrice.Text, out var result) ? result : (double?)null;
            string status = txtStatus.Text;

            var rooms = _roomService.SearchRooms(roomType, price, status);
            dataGridRooms.ItemsSource = rooms;
        }



        private void dataGridRooms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridRooms.SelectedItem is Room selectedRoom)
            {
                // Populate TextBoxes with selected room details
                txtRoomType.Text = selectedRoom.RoomType;
                txtPrice.Text = selectedRoom.Price?.ToString(); // Ensure Price is nullable
                txtStatus.Text = selectedRoom.Status;
            }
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

        private void btnStatistic_Click(object sender, RoutedEventArgs e)
        {
            var statistic = new Statistic();
            statistic.Show();
            this.Close(); // Close current window
        }
    }
}