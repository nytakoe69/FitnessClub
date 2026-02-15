namespace FitnessClub.Models
{
    public class WorkoutType
    {
        public int Id { get; set; }
        public string Name { get; set; } // Йога, Пилатес, Силовая и т.д.
        public string Description { get; set; }
        public int DurationMinutes { get; set; } // Длительность в минутах
    }
}
