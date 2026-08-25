using System.ComponentModel.DataAnnotations;

namespace Rentals.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Country { get; set; }

        public List<Car> Cars{ get; set; }


    }
}
