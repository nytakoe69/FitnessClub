using System;

namespace FitnessClub.Models
{
    public class WorkoutSchedule
    {
        public int Id { get; set; }
        public int WorkoutTypeId { get; set; }
        public int TrainerId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int MaxParticipants { get; set; }
        public int RoomNumber { get; set; } // Номер зала

        // Связи с другими классами (для отображения в таблице)
        public WorkoutType WorkoutType { get; set; }
        public Trainer Trainer { get; set; }
    }
}
