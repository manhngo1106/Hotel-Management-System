using HotelManagementPRN212.dal;
using HotelManagementPRN212.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementPRN212.service
{
    public class RoomService
    {
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        // Get all rooms
        public List<Room> GetRooms()
        {
            return _roomRepository.GetAllRooms();
        }

        // Get room by ID
        public Room GetRoomById(int id)
        {
            return _roomRepository.GetRoomById(id);
        }

        // Add a new room
        public void AddRoom(Room room)
        {
            _roomRepository.AddRoom(room);
        }

        // Update an existing room
        public void UpdateRoom(Room room)
        {
            _roomRepository.UpdateRoom(room);
        }

        // Delete room and its associated bookings
        public void DeleteRoom(int id)
        {
            _roomRepository.DeleteRoom(id);
        }

        // Search rooms based on criteria (room type, price, status)
        public List<Room> SearchRooms(string roomType, double? price, string status)
        {
            var rooms = _roomRepository.GetAllRooms();

            return rooms.Where(r => // Kiểm tra RoomID
                (string.IsNullOrEmpty(roomType) || (r.RoomType != null && r.RoomType.Contains(roomType))) &&  // Kiểm tra RoomType
                (!price.HasValue || r.Price == price) &&  // Kiểm tra Price
                (string.IsNullOrEmpty(status) || (r.Status != null && r.Status.Contains(status)))  // Kiểm tra Status
            ).ToList();
        }
    }
}
