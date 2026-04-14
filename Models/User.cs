using System;

namespace SignInWorkout.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPassword { get; set; }
        public string? UserMobile { get; set; }
        public DateTime UBDate { get; set; }
        public DateTime RegDate { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}
