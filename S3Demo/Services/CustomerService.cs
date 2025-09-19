using S3Demo.Models;

namespace S3Demo.Services
{
    public class CustomerService
    {
        public List<Customer> customerList;

        public CustomerService()
        {
            customerList = new List<Customer>()
            {
                  new Customer() { CustomerID = 1 , Name = "FpolyHN", Address= "hn" },
                  new Customer() { CustomerID = 2, Name = "FpolyHCM", Address= "hcm" },
                  new Customer() { CustomerID = 3, Name = "FpolyDN", Address= "dn" },
                  new Customer() { CustomerID = 4, Name = "FpolyCT", Address= "ct" },
                  new Customer() { CustomerID = 5, Name = "FpolyTN", Address= "tn" }
            };
        }

        public Customer GetCustomerById(int? id) {
            var customer = customerList.FirstOrDefault( c => c.CustomerID == id); 
            return customer;
        }
    }
}
