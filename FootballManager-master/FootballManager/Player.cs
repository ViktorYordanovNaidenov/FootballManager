using System;

namespace FootballManager
{
    public class Player
    {
        public int PlayerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public string Nationality { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? CurrentClubId { get; set; }
        public int? KitNumber { get; set; }
        public bool IsActive { get; set; }
    }
}