namespace FitnessClub.Models
{
    public class MembershipType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DurationDays { get; set; }
        public int VisitsCount { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
    }
}
