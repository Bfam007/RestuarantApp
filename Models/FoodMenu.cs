namespace RestuarantApp.Models
{
    public class FoodMenu
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }

        public static List<FoodMenu> foodMenus =
            [
                new FoodMenu {Id = 1, Name = "Fried Rice", Description = "Rice cook with differen flavors", Category = "Grains", Price = 45.5m, IsAvailable = true},
                new FoodMenu {Id = 2, Name = "Salad", Description = "Vegetable mixtures", Category = "Veggies", Price = 12.5m, IsAvailable = true}

            ];

    }
}
