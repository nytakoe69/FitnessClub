using System;

namespace FitnessClub.Models
{
    public class Visit
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime VisitTime { get; set; }
        public int? MembershipId { get; set; }

        public Client Client { get; set; }
        public Membership Membership { get; set; }
    }
}
