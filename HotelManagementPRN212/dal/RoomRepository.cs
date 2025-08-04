using HotelManagementPRN212.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementPRN212.dal
{
    public class RoomRepository : IRoomRepository
    {
        private readonly hotel_manageContext _context;

        public RoomRepository(hotel_manageContext context)
        {
            _context = context;
        }

        public List<Room> GetAllRooms()
        {
            return _context.Rooms.ToList();
        }

        public Room GetRoomById(int roomId)
        {
            return _context.Rooms.FirstOrDefault(r => r.RoomId == roomId);
        }

        public void AddRoom(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
        }

        public void UpdateRoom(Room room)
        {
            _context.Rooms.Update(room);
            _context.SaveChanges();
        }

        public void DeleteRoom(int roomId)
        {
            var room = _context.Rooms.FirstOrDefault(r => r.RoomId == roomId);
            if (room != null)
            {
                // Get all bookings associated with the room
                var bookings = _context.Bookings.Where(b => b.RoomId == roomId).ToList();

                // Delete all associated bookings
                foreach (var booking in bookings)
                {
                    _context.Bookings.Remove(booking);
                }

                // Delete the room
                _context.Rooms.Remove(room);
                _context.SaveChanges();
            }
        }
    }
}
