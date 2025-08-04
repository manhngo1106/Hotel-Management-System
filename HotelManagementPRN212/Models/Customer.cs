using System;
using System.Collections.Generic;

namespace HotelManagementPRN212.Models
{
    public partial class Customer
    {
        public Customer()
        {
            Bookings = new HashSet<Booking>();
        }

        public int CustomerId { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Password { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
