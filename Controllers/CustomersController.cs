using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestuarantApp.Models;
using System.Configuration;

namespace RestuarantApp.Controllers
{
    public class CustomersController : Controller
    {
        // GET: CustomersController
        public ActionResult Index()
        {
            var customers = Customer.customers.ToList();
            return View(customers);
        }

        // GET: CustomersController/Details/5
        public ActionResult Details(int id)
        {
            var customer = Customer.customers.SingleOrDefault(x => x.Id == id);
            return View(customer);
        }

        // GET: CustomersController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CustomersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Customer customer)
        {
            try
            {
                customer.Id = Customer.customers.Count + 1;
                Customer.customers.Add(customer);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CustomersController/Edit/5
        public ActionResult Edit(int id)
        {
            var customer = Customer.customers.SingleOrDefault(x =>x.Id == id);
            return View(customer);
        }

        // POST: CustomersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Customer customer)
        {
            try
            {
                var cust = Customer.customers.SingleOrDefault(x =>x.Id == id);
                cust.Name = customer.Name;
                cust.Address = customer.Address;
                cust.City = customer.City;
                cust.PhoneNumber = customer.PhoneNumber;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CustomersController/Delete/5
        public ActionResult Delete(int id)
        {
            var customer = Customer.customers.SingleOrDefault(x => x.Id == id);
            return View(customer);
        }

        // POST: CustomersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Customer customer)
        {
            try
            {
                var cust = Customer.customers.SingleOrDefault(x => x.Id == id);
                Customer.customers.Remove(cust);
                return RedirectToAction(nameof(Index));
            }
            catch
            {

                return View();
            }
        }
    }
}
