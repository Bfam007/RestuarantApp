using Microsoft.AspNetCore.Identity;

namespace RestuarantApp.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PhoneNumber { get; set; }

        public static List<Customer> customers =
        [
            new Customer { Id = 1, Name = "Bodun Fam", Address = "3565 Timberglen RD", City = "Dallas", PhoneNumber = "6827587900" },
            new Customer { Id = 2, Name = "Femi Adeyemi", Address = "301 Debbie Lane", City = "Mansfield", PhoneNumber = "214675550"}
        ];
    }
}
