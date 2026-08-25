using System.ComponentModel.DataAnnotations;

namespace Rentals.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        public string FullName { get; set; }

        public string DrivingLicenseNumber { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public List<Rental> Rentals { get; set; }

    }
}
