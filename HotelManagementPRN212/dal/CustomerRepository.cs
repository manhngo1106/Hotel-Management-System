using HotelManagementPRN212.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementPRN212.dal
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly hotel_manageContext _context;

        public CustomerRepository(hotel_manageContext context)
        {
            _context = context;
        }

        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }

        public Customer GetCustomerById(int customerId)
        {
            return _context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
        }

        public void AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        public void UpdateCustomer(Customer customer)
        {
            _context.Customers.Update(customer);
            _context.SaveChanges();
        }



        public void DeleteCustomer(int customerId)
        {

            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (customer != null)
            {
                var bookings = _context.Bookings.Where(b => b.CustomerId == customerId).ToList();

                // Delete all associated bookings
                foreach (var booking in bookings)
                {
                    _context.Bookings.Remove(booking);
                }

                // Delete
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
        }
    }
}
