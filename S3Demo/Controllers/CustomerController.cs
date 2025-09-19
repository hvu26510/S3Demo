using Microsoft.AspNetCore.Mvc;
using S3Demo.Models;
using S3Demo.Services;

namespace S3Demo.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            Customer customer = new Customer();
            return View(customer);
        }

        public string Hello(int? id)
        {
            CustomerService customerService = new CustomerService();
            var cus = customerService.GetCustomerById(id);
            return "Hê lô đồng chí" + cus.Name;
        }

       
        public IActionResult GetByID(int? id)
        {
            CustomerService customerService = new CustomerService();
           
            return View(customerService.GetCustomerById(id));
        }
    }
}
