using HotelManagementPRN212.dal;
using HotelManagementPRN212.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementPRN212.service
{
    public class CustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        // Get all customers
        public List<Customer> GetCustomers()
        {
            return _customerRepository.GetAllCustomers();
        }

        // Get customer by ID
        public Customer GetCustomerById(int id)
        {
            return _customerRepository.GetCustomerById(id);
        }

        // Add a new customer
        public void AddCustomer(Customer customer)
        {
            _customerRepository.AddCustomer(customer);
        }

        // Update an existing customer
        public void UpdateCustomer(Customer customer)
        {
            _customerRepository.UpdateCustomer(customer);
        }

        // Delete customer
        public void DeleteCustomer(int id)
        {
            _customerRepository.DeleteCustomer(id);
        }

        // Search customers based on criteria (name, email, etc.)
        public List<Customer> SearchCustomers(string name, string email)
        {
            var customers = _customerRepository.GetAllCustomers();

            return customers.Where(c =>
                (string.IsNullOrEmpty(name) || (c.Name != null && c.Name.Contains(name))) &&  // Kiểm tra tên
                (string.IsNullOrEmpty(email) || (c.Email != null && c.Email.Contains(email)))  // Kiểm tra email
            ).ToList();
        }
    }
}
