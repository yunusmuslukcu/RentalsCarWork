using System.ComponentModel.DataAnnotations;

namespace Rentals.Models
{
    public class Rental
    {
        [Key]
        public int Id { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public Decimal TotalPrice { get; set; }

        public Car Car { get; set; }
        public int CarId { get; set; }

        public Customer Customer { get; set; }
        public int CustomerId { get; set; }
    }
}
