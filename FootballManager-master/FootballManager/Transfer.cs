using System;

namespace FootballManager
{
    public class Transfer
    {
        public int PlayerId { get; set; }
        public int? FromClubId { get; set; }
        public int ToClubId { get; set; }
        public decimal TransferFee { get; set; }
        public DateTime TransferDate { get; set; }
    }
}