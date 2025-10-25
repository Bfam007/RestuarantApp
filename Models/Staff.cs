namespace RestuarantApp.Models
{
    public class Staff
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string Jobtitle { get; set; }

        public static List<Staff> staffs =
            [
                new Staff {Id = 1, Name = "Daniel Jone", Gender = "Male", Age = 35, Jobtitle = "Manager"},
                new Staff {Id = 2, Name = "Kimberly Smith", Gender = "Female", Age = 25, Jobtitle = "waiter"}

            ];

    }
}
