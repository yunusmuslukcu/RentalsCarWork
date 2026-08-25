using Microsoft.AspNetCore.Mvc;
using Rentals.Models;

namespace Rentals.Controllers
{
    public class CustomerController : Controller
    {
        public readonly RentalContext dbcontext;

        public CustomerController(RentalContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // 1. Listeleme: Müşterileri alfabetik olarak A'dan Z'ye sırala
        [HttpGet]
        public IActionResult Index()
        {
            var list = dbcontext.Customers
                .OrderBy(c => c.FullName)
                .ToList();

            return View(list);
        }

        // Ekleme Sayfası
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Ekleme İşlemi
        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            dbcontext.Customers.Add(customer);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // 2. Güncelleme Sayfası: Müşteriyi FirstOrDefault ile bul
        [HttpGet]
        public IActionResult Update(int id)
        {
            var result = dbcontext.Customers.FirstOrDefault(c => c.Id == id);
            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        // Güncelleme İşlemi
        [HttpPost]
        public IActionResult Update(Customer customer)
        {
            dbcontext.Customers.Update(customer);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // 3. Silme Sayfası: Silinecek müşteriyi FirstOrDefault ile bul
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbcontext.Customers.FirstOrDefault(c => c.Id == id);
            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        // 4. Silme İşlemi: ID üzerinden entity'yi bulup kaldır
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var customer = dbcontext.Customers.FirstOrDefault(c => c.Id == id);
            if (customer != null)
            {
                dbcontext.Customers.Remove(customer);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}