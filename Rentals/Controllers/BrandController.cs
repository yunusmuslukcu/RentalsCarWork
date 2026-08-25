using Microsoft.AspNetCore.Mvc;
using Rentals.Models;

namespace Rentals.Controllers
{
    public class BrandController : Controller
    {
        public readonly RentalContext dbcontext;

        public BrandController(RentalContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // 1. Listeleme: Markaları alfabetik olarak A'dan Z'ye sırala
        [HttpGet]
        public IActionResult Index()
        {
            var list = dbcontext.Brands
                .OrderBy(b => b.Name)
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
        public IActionResult Create(Brand brand)
        {
            dbcontext.Brands.Add(brand);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // 2. Güncelleme Sayfası: Markayı FirstOrDefault ile bul
        [HttpGet]
        public IActionResult Update(int id)
        {
            var result = dbcontext.Brands.FirstOrDefault(b => b.Id == id);
            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        // Güncelleme İşlemi
        [HttpPost]
        public IActionResult Update(Brand brand)
        {
            dbcontext.Brands.Update(brand);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        // 3. Silme Sayfası: Silinecek markayı FirstOrDefault ile bul
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = dbcontext.Brands.FirstOrDefault(b => b.Id == id);
            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        // 4. Silme İşlemi: ID üzerinden entity'yi bul ve sil
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var brand = dbcontext.Brands.FirstOrDefault(b => b.Id == id);
            if (brand != null)
            {
                dbcontext.Brands.Remove(brand);
                dbcontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}