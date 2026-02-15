using System;

namespace FitnessClub.Models
{
    public class Membership
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int MembershipTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int StatusId { get; set; }
        public decimal Price { get; set; }
        public int? FrozenDays { get; set; }

        // Эти свойства пока не используем, но оставим
        public Client Client { get; set; }
        public MembershipType MembershipType { get; set; }
    }
}
