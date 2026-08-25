using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rentals.Models;

namespace Rentals.Controllers
{
    public class CarController : Controller
    {
        public readonly RentalContext dbcontext;

        public CarController(RentalContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        //Listeleme
        [HttpGet]
        public IActionResult Index()
        {
            var list = dbcontext.Cars
                .Include(c => c.Brand)
                .OrderByDescending(c => c.Id)
                .ToList();

            return View(list);
        }

        //Ekleme tarafında kullanıcıya öncelikle listeyi göstermemiz gerekir.

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Brands = dbcontext.Brands
                .OrderBy(b => b.Name)
                .ToList();

            return View();
        }

        //Ekleme tarafında kullanıcıdan veri alacağız.

        [HttpPost]

        public IActionResult Create(Car car)
        {
            dbcontext.Cars.Add(car);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        //Güncelleme işlemi için öncelikle veriyi çekiyoruz.

        [HttpGet]
        public IActionResult Update(int id)
        {
            var result = dbcontext.Cars.FirstOrDefault(c => c.Id == id);
            if (result == null)
            {
                return NotFound();
            }

            ViewBag.Brands = dbcontext.Brands
                .OrderBy(b => b.Name)
                .ToList();

            return View(result);
        }

        //Güncelleme işleminde kullanıcı tarafına değişiklik yapması için getiridğimiz veri üzerinde değişkilik vakti

        [HttpPost]

        public IActionResult Update(Car car)
        {
            dbcontext.Cars.Update(car);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        //Silme işlemi
        [HttpGet]

        public IActionResult Delete(int id)
        {
            var result = dbcontext.Cars
                 .Include(c => c.Brand)
                 .FirstOrDefault(c => c.Id == id);

            return View(result);
        }

        [HttpPost]
        public IActionResult DeleteConfirm(int id)
        {
            var car = dbcontext.Cars.FirstOrDefault(c => c.Id == id);
            if (car != null)
            {
                dbcontext.Cars.Remove(car);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
