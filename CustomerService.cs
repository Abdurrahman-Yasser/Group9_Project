using System;
using System.Collections.Generic;
namespace Group9_Project
{
    // Mohammed's Work - Revised - Refined
    public class CustomerService
    {
        public List<Customer> customers = new List<Customer>();
        //private Customer _customer = new Customer();
        private readonly NameService _nameService;

        public CustomerService(NameService nameService)
        {
            _nameService = nameService;
        }

        public Customer GetById(int id)
        {
            Customer? customer = customers.FirstOrDefault(customer => customer.Id == id);

            if (customer != null)
            {
                return customer;
            }
            else
            {
                Console.WriteLine("Doesn't Exist");
                return null;
            }
        }

        public bool Add(Customer customer)
        {
            if (customer != null && customer.Name != null)
            {
                customers.Add(customer);
                Console.WriteLine("Customer " + customer.Id + " Has been Added.");
                _nameService.Add_Name(customer.Name);
                return true;
            }
            else { Console.WriteLine("Try again"); return false; }
        }

        public bool Edit(int id, string newName, string newPhoneNumber)
        {
            Customer customer = GetById(id);

            if (customer == null)
            {
                return false;
            }

            customer.Name = newName;
            customer.PhoneNumber = newPhoneNumber;
            return true;
        }

        public bool Delete(int id)
        {
            Customer customer = GetById(id);

            if (customer == null)
            {
                return false;
            }

            customers.Remove(customer);
            return true;
        }
    }
}
