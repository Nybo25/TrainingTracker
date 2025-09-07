using System;
using System.Collections.Generic;

namespace Training.Api.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? DisplayName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Workout> Workouts { get; set; } = new List<Workout>();
        public ICollection<Goal> Goals { get; set; } = new List<Goal>();
    }
}

