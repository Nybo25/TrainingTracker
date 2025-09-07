using System;
using System.Collections.Generic;

namespace Training.Api.Models
{
    public class Workout
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public string Type { get; set; } = null!; // boxing, run, strength
        public DateTime Date { get; set; }
        public int? DurationMinutes { get; set; }
        public int? AvgHeartRate { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}

