using HotelManagementPRN212.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementPRN212.dal
{
    class BookingRepository : IBookingRepository
    {
        private readonly hotel_manageContext _context;

        public BookingRepository(hotel_manageContext context)
        {
            _context = context;
        }

        public List<Booking> GetAllBookings()
        {
            return _context.Bookings.Include(b => b.Customer).Include(b => b.Room).ToList();
        }

        public Booking GetBookingById(int bookingId)
        {
            return _context.Bookings.FirstOrDefault(b => b.BookingId == bookingId);
        }

        public void AddBooking(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public void UpdateBooking(Booking booking)
        {
            _context.Bookings.Update(booking);
            _context.SaveChanges();
        }

        public void DeleteBooking(int bookingId)
        {
            var booking = _context.Bookings.FirstOrDefault(b => b.BookingId == bookingId);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();
            }
        }
        public double CalculateTotalPrice(int roomId, DateTime checkInDate, DateTime checkOutDate)
        {
            // Lấy thông tin phòng dựa trên roomId
            Room room = _context.Rooms.FirstOrDefault(r => r.RoomId == roomId);

            if (room == null)
            {
                throw new ArgumentException("Room with the provided ID does not exist.");
            }

            // Kiểm tra giá phòng có null không
            if (room.Price == null)
            {
                throw new InvalidOperationException("Room price cannot be null.");
            }

            // Tính số ngày lưu trú
            int totalDays = (checkOutDate - checkInDate).Days;

            if (totalDays <= 0)
            {
                throw new ArgumentException("Check-out date must be after the check-in date.");
            }

            // Tính tổng giá dựa trên giá phòng hàng ngày
            double totalPrice = totalDays * room.Price.Value; // Sử dụng Value để lấy giá trị của Price

            return totalPrice;
        }
    }
}
