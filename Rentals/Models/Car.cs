using System.ComponentModel.DataAnnotations;

namespace Rentals.Models
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Plate { get; set; }

        public decimal DailyPrice { get; set; }

        public bool IsRented { get; set; }

        public Brand Brand { get; set; } 
        public int BrandId { get; set; }


    }
}
