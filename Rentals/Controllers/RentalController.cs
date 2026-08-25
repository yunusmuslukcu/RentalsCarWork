using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rentals.Models;

namespace Rentals.Controllers
{
    public class RentalController : Controller
    {
        public readonly RentalContext dbcontext;

        public RentalController(RentalContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // Listeleme
        [HttpGet]
        public IActionResult Index()
        {
            var list = dbcontext.Rentals
                .Include(rental => rental.Car)
                .Include(rental => rental.Customer)
                .OrderByDescending(rental => rental.StartDate)
                .ToList();

            return View(list);
        }

        // Ekleme Sayfası
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.AvailableCars = dbcontext.Cars
                .Where(car => !car.IsRented)
                .ToList();

            ViewBag.Customers = dbcontext.Customers.ToList();
            return View();
        }

        // Ekleme İşlemi
        [HttpPost]
        public IActionResult Create(Rental rental)
        {
            var car = dbcontext.Cars.FirstOrDefault(c => c.Id == rental.CarId);
            if (car != null)
            {
                car.IsRented = true;

                var totalDays = (rental.EndDate - rental.StartDate).Days;
                rental.TotalPrice = (totalDays > 0 ? totalDays : 1) * car.DailyPrice;
            }

            dbcontext.Rentals.Add(rental);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // Güncelleme Sayfası
        [HttpGet]
        public IActionResult Update(int id)
        {
            var result = dbcontext.Rentals.FirstOrDefault(r => r.Id == id);
            if (result == null)
            {
                return NotFound();
            }

            ViewBag.Cars = dbcontext.Cars.ToList();
            ViewBag.Customers = dbcontext.Customers.ToList();
            return View(result);
        }

        // Güncelleme İşlemi
        [HttpPost]
        public IActionResult Update(Rental rental)
        {
            dbcontext.Rentals.Update(rental);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // Silme Onay Sayfası
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbcontext.Rentals
                .Include(r => r.Car)
                .Include(r => r.Customer)
                .FirstOrDefault(r => r.Id == id);

            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        // Silme İşlemi (Araç durumunu tekrar boşa çıkararak siler)
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var rental = dbcontext.Rentals.FirstOrDefault(r => r.Id == id);
            if (rental != null)
            {
                // Kiralanan aracı bulup tekrar müsait (IsRented = false) yapıyoruz
                var car = dbcontext.Cars.FirstOrDefault(c => c.Id == rental.CarId);
                if (car != null)
                {
                    car.IsRented = false;
                }

                dbcontext.Rentals.Remove(rental);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}