namespace hubd.models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Patronymic { get; set; }
        public string GroupNumber { get; set; } = string.Empty;
        public string RequestDescription { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsTaskCompleted { get; set; }
        public DateTime? TaskCompletedAt { get; set; }
        public string? TaskCompletionNotes { get; set; }
    }
}