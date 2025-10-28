using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DevExpressCRUDApp.Models;
namespace DevExpressCRUDApp.Controllers
{
    public class CustomersController : Controller
    {
        // GET: Customers
        public ActionResult Index()
        {
            DevExpressDbEntities1 entities1 = new DevExpressDbEntities1();
            return View(from books in entities1.Books.Take(5) select books);

            //    var customers = new List<Customer>
            //{
            //    new Customer { Id = 1, Name = "dawood", City = "Kerala" },
            //    new Customer { Id = 2, Name = "ibrahim", City = "Bangalore" }
            //};

            //    return View(customers);
        }
    }
}

