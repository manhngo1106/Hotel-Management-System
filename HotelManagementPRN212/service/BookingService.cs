using HotelManagementPRN212.dal;
using HotelManagementPRN212.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementPRN212.service
{
    public class BookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public List<Booking> GetBookings()
        {
            return _bookingRepository.GetAllBookings();
        }

        public Booking GetBookingById(int id)
        {
            return _bookingRepository.GetBookingById(id);
        }

        public void AddBooking(Booking booking)
        {
            // Kiểm tra nếu người dùng không chọn phòng
            if (booking.RoomId == null)
            {
                throw new ArgumentException("Room must be selected.");
            }

            // Kiểm tra nếu ngày nhận phòng hoặc ngày trả phòng là null
            if (booking.CheckInDate == null || booking.CheckOutDate == null)
            {
                throw new ArgumentException("Check-in and check-out dates must be provided.");
            }

            // Kiểm tra ngày trả phòng phải sau ngày nhận phòng
            if (booking.CheckInDate >= booking.CheckOutDate)
            {
                throw new ArgumentException("Check-out date must be after check-in date.");
            }

            // Kiểm tra phòng có khả dụng không
            if (IsRoomAvailable(booking.RoomId.Value, booking.CheckInDate.Value, booking.CheckOutDate.Value))
            {
                _bookingRepository.AddBooking(booking);
            }
            else
            {
                throw new InvalidOperationException("The room is already booked for the selected dates.");
            }
        }

        public void UpdateBooking(Booking booking)
        {
            _bookingRepository.UpdateBooking(booking);
        }

        public void DeleteBooking(int id)
        {
            _bookingRepository.DeleteBooking(id);
        }

        public double CalculateTotalPrice(int roomId, DateTime checkInDate, DateTime checkOutDate)
        {
            // Use the repository method to calculate the total price
            return _bookingRepository.CalculateTotalPrice(roomId, checkInDate, checkOutDate);
        }

        // Phương thức kiểm tra xem phòng có khả dụng hay không
        private bool IsRoomAvailable(int roomId, DateTime checkInDate, DateTime checkOutDate)
        {
            var bookings = _bookingRepository.GetAllBookings();

            // Kiểm tra xem có đặt phòng nào trùng với khoảng thời gian không
            return !bookings.Any(b => b.RoomId == roomId &&
                                       ((b.CheckInDate >= checkInDate && b.CheckInDate < checkOutDate) ||
                                        (b.CheckOutDate > checkInDate && b.CheckOutDate <= checkOutDate)));
        }
    }
}
