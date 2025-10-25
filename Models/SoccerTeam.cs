namespace RestuarantApp.Models
{
    public class SoccerTeam
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string StadiumName { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string League { get; set; }
        public int FoundedYear { get; set; }
        public string HeadCoach { get; set; }

        public static List<SoccerTeam> soccerTeams =
        [
            new SoccerTeam { Id = 1, Name = "Chelsea FC", StadiumName = "Stamford Bridge", City = "London", Country = "United Kingdom", League = "Premiership", FoundedYear = 1905, HeadCoach = "Enzo Maresca"},
            new SoccerTeam { Id = 2, Name = "Real Madrid", StadiumName = "Bernabeu", City = "Madrid", Country = "Spain", League = "La Liga", FoundedYear = 1902, HeadCoach = "Xavi Alonso"}
        ];
    }
}
