using System;

namespace Training.Api.Models
{
    public class Exercise
    {
        public Guid Id { get; set; }
        public Guid WorkoutId { get; set; }
        public Workout Workout { get; set; } = null!;
        public string Name { get; set; } = null!;
        public double? WeightKg { get; set; }
        public int? Sets { get; set; }
        public int? Reps { get; set; }
        public int? Round { get; set; }
        public int? RoundTimeSeconds { get; set; }
        public double? DistanceKm { get; set; }
        public string? Notes { get; set; }
    }
}
