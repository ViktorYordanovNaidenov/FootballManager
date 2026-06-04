using System;

namespace FootballManager
{
    public class Club
    {
        public int ClubId { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Stadium { get; set; }
        public int? FoundedYear { get; set; } // Въпросителната означава, че може да бъде null (ако не въведат година)
    }
}